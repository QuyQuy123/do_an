using AutoMapper;
using DocumentFormat.OpenXml.Drawing;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using Org.BouncyCastle.Ocsp;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UniversityManagement.Common.Helpers;
using UniversityManagement.Data.Models;
using UniversityManagement.Data.UOW;
using UniversityManagement.Infrastructure.Services;
using UniversityManagement.Infrastructure.Services.Logging;
using UniversityManagement.Models;
using UniversityManagement.Models.Note;
using UniversityManagement.Models.Schedule;
using X.PagedList;
using static UniversityManagement.Common.Constants;

namespace UniversityManagement.Services.Services
{
    public interface IScheduleService
    {
        Task<BaseResponseNew<List<Class>>> GetClass();
        Task<BaseResponseNew<List<Class>>> GetClassesByTeacher(string teacherId, string academicYear);
        Task<BaseResponseNew<List<UserModelGetByParent>>> GetStudentByParent(string parentId);
        Task<BaseResponseNew<List<ScheduleResponseViewModel>>> GetTeacherScheduleByWeekAsync(
        string teacherId,
        List<string> roles,
        string className,
        string academicYear,
        string startDate,
        string endDate);
        Task<BaseResponse> TakeAttendance(
       string teacherId,
       NoteRequestModel model
       );
        Task<BaseResponseNew<List<ScheduleResponseViewModel>>> GetStudentScheduleByWeekAsync(
        string parentId,
        string className,
        string academicYear,
        string startDate,
        string endDate,
        string studentId);
        Task<BaseResponseNew<List<UserModelGetByClass>>> GetStudentByClass(string teacherId, int classId);
        Task<BaseResponseNew<List<Note>>> GetTakeAttendance(
      string teacherId,
       int classScheduleId);
        Task<BaseResponse> ImportWeeklyScheduleExcel([FromForm] ImportScheduleFormModel file);
        Task<byte[]> ExportWeeklyScheduleExcelAsync(string className, string academicYear, string startDate, string endDate);

    }
    public class ScheduleService : IScheduleService
    {
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        readonly LoggerService<ScheduleService> _logger;
        //private readonly ILogger //_logger = Log.ForContext<BannerService>();

        public ScheduleService(IMapper mapper, IUnitOfWork unitOfWork)
        {
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _logger = new LoggerService<ScheduleService>();
        }

        public async Task<BaseResponseNew<List<Class>>> GetClass()
        {
            var classRoom = await _unitOfWork.ClassRepository.GetAll();
            return BaseResponseNew<List<Class>>.Success(classRoom.ToList());

        }

        public async Task<BaseResponseNew<List<Class>>> GetClassesByTeacher(string teacherId, string academicYear)
        {
            try
            {
                // Get distinct class IDs where teacher has schedules in the specified academic year
                var classIds = (await _unitOfWork.ClassScheduleRepository
                    .FindBy(s => s.TeacherId == teacherId && 
                                 s.AcademicYear == academicYear && 
                                 !s.IsDeleted))
                    .Select(s => s.ClassId)
                    .Distinct()
                    .ToList();

                if (!classIds.Any())
                {
                    return BaseResponseNew<List<Class>>.Success(new List<Class>());
                }

                // Get class details
                var classes = (await _unitOfWork.ClassRepository
                    .FindBy(c => classIds.Contains(c.Id) && !c.IsDeleted))
                    .ToList();

                return BaseResponseNew<List<Class>>.Success(classes);
            }
            catch (Exception ex)
            {
                _logger.Error("GetClassesByTeacher: " + ex.StackTrace);
                return BaseResponseNew<List<Class>>.FailedMessage("Lỗi khi lấy danh sách lớp");
            }
        }

        public async Task<BaseResponseNew<List<UserModelGetByParent>>> GetStudentByParent(string parentId)
        {
            var studentList = (await _unitOfWork.UserRepository.FindBy(x => x.ParentId == parentId)).ToList();
            var studentIdList = studentList.Select(x => x.Id).ToList();
            var studentById = (await _unitOfWork.StudentClassRepository.FindBy(x => studentIdList.Contains(x.StudentId) && x.AcademicYear == StringHelper.GetCurrentAcademicYear() && !x.IsDeleted, "Class.Grade")).ToList();
            return BaseResponseNew<List<UserModelGetByParent>>.Success(studentList.Select(x => new UserModelGetByParent { StudentId = x.Id, StudentName = x.FullName, ClassName = studentById != null && studentById.FirstOrDefault(s => s.StudentId == x.Id) != null ? studentById.FirstOrDefault(s => s.StudentId == x.Id).Class.Name : "", GradeName = studentById != null && studentById.FirstOrDefault(s => s.StudentId == x.Id) != null ? studentById.FirstOrDefault(s => s.StudentId == x.Id).Class.Grade.Name : "" }).ToList());
        }

        public async Task<BaseResponseNew<List<UserModelGetByClass>>> GetStudentByClass(string teacherId, int classId)
        {
            var studentIdList = (await _unitOfWork.StudentClassRepository
                .FindBy(x => x.ClassId == classId && !x.IsDeleted))
                .Select(x => x.StudentId)
                .ToList();

            var students = (await _unitOfWork.UserRepository
                .FindBy(x => studentIdList.Contains(x.Id) && !x.IsDeleted && x.Active))
                .ToList();

            var parentIds = students.Where(s => !string.IsNullOrEmpty(s.ParentId))
                .Select(s => s.ParentId)
                .Distinct()
                .ToList();

            var parents = parentIds.Count == 0
                ? new List<User>()
                : (await _unitOfWork.UserRepository.FindBy(x => parentIds.Contains(x.Id) && !x.IsDeleted)).ToList();

            var parentDict = parents.ToDictionary(p => p.Id, p => p);

            var result = students.Select(s =>
            {
                parentDict.TryGetValue(s.ParentId ?? "", out var p);
                return new UserModelGetByClass
                {
                    StudentId = s.Id,
                    StudentName = s.FullName,
                    ParentId = s.ParentId,
                    ParentName = p?.FullName,
                    ParentPhoneNumber = p?.PhoneNumber
                };
            }).ToList();

            return BaseResponseNew<List<UserModelGetByClass>>.Success(result);
        }

        public async Task<BaseResponseNew<List<ScheduleResponseViewModel>>> GetTeacherScheduleByWeekAsync(
        string teacherId,
       List<string> roles,
        string className,
        string academicYear,
        string startDate,
        string endDate)
        {
            try
            {
                // Lấy lớp theo tên (case-insensitive and trimmed)
                var classNameLower = className?.Trim()?.ToLower();
                var classRoom = await _unitOfWork.ClassRepository.Get(c => c.Name.ToLower() == classNameLower);

                if (classRoom == null)
                    return BaseResponseNew<List<ScheduleResponseViewModel>>.FailedMessage("Không tìm thấy lớp học");
                var startDateFormat = DateTime.ParseExact(startDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                var endDateFormat = DateTime.ParseExact(endDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                // Truy vấn lịch
                var schedules = (await _unitOfWork.ClassScheduleRepository.
                    FindBy(s =>
                        ((roles.Contains(RoleName.Admin)) || s.TeacherId == teacherId) &&
                        s.ClassId == classRoom.Id &&
                        s.IsDeleted == false &&
                        s.AcademicYear == academicYear &&
                        s.Date >= startDateFormat && s.Date <= endDateFormat))
                    .OrderBy(s => s.Date)
                    .ThenBy(s => s.Period)
                    .Select(s => new ScheduleResponseViewModel
                    {
                        ScheduleId = s.Id,
                        Date = s.Date,
                        DayOfWeek = s.Date.DayOfWeek.ToString(),
                        Period = s.Period,
                        SubjectName = s.Subject.Name,
                        ClassName = s.Class.Name
                    })
                    .ToList();
                return BaseResponseNew<List<ScheduleResponseViewModel>>.Success(schedules);
            }
            catch (Exception ex)
            {
                _logger.Error("GetTeacherScheduleByWeekAsync: " + ex.StackTrace);
                return BaseResponseNew<List<ScheduleResponseViewModel>>.FailedMessage(ex.Message);
            }
        }

        public async Task<BaseResponseNew<List<ScheduleResponseViewModel>>> GetStudentScheduleByWeekAsync(
        string parentId,
        string className,
        string academicYear,
        string startDate,
        string endDate,
        string studentId)
        {
            try
            {
                var classByStudentId = await _unitOfWork.StudentClassRepository.Get(x => x.StudentId == studentId && x.AcademicYear == academicYear && !x.IsDeleted);
                if (classByStudentId == null)
                    return BaseResponseNew<List<ScheduleResponseViewModel>>.FailedMessage("Không tìm thấy lớp học");

                var startDateFormat = DateTime.ParseExact(startDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                var endDateFormat = DateTime.ParseExact(endDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                var userCheck = await _unitOfWork.UserRepository.Get(x => x.Id == studentId && x.ParentId == parentId);
                if (userCheck == null)
                {
                    return BaseResponseNew<List<ScheduleResponseViewModel>>.FailedMessage("Thông tin học sinh không khớp");
                }
                var schedules = (await _unitOfWork.ClassScheduleRepository.
                    FindBy(s =>
                        s.ClassId == classByStudentId.ClassId &&
                        s.AcademicYear == academicYear &&
                        s.IsDeleted == false &&
                        s.Date >= startDateFormat && s.Date <= endDateFormat))
                    .OrderBy(s => s.Date)
                    .ThenBy(s => s.Period)
                    .Select(s => new ScheduleResponseViewModel
                    {
                        ScheduleId = s.Id,
                        Date = s.Date,
                        DayOfWeek = s.Date.DayOfWeek.ToString(),
                        Period = s.Period,
                        SubjectName = s.Subject.Name,
                        ClassName = s.Class.Name,
                        TeacherName = s.Teacher.FullName
                    })
                    .ToList();
                var scheduleIdList = schedules.Select(x => x.ScheduleId).ToList();
                var noteList = (await _unitOfWork.NoteRepository.FindBy(x => x.StudentId == studentId && scheduleIdList.Contains(x.ClassScheduleId) && x.IsDeleted == false)).ToList();
                foreach (var item in schedules)
                {
                    var note = noteList?.FirstOrDefault(x => x.ClassScheduleId == item.ScheduleId);
                    if (note != null)
                    {
                        item.IsPresent = note.IsPresent;
                        item.NoteText = note.NoteText;
                    }

                }
                return BaseResponseNew<List<ScheduleResponseViewModel>>.Success(schedules);
            }
            catch (Exception ex)
            {
                _logger.Error("GetStudentScheduleByWeekAsync: " + ex.StackTrace);
                return BaseResponseNew<List<ScheduleResponseViewModel>>.FailedMessage(ex.Message);
            }

        }

        public async Task<BaseResponse> TakeAttendance(
      string teacherId,
       NoteRequestModel model
       )
        {
            try
            {
                if (model == null || model.NoteList == null || model.NoteList.Count == 0)
                {
                    return BaseResponse.Ok("Dữ liệu đầu vào không đúng", false);
                }
                var classSchedule = await _unitOfWork.ClassScheduleRepository.Get(x => x.Id == model.ClassScheduleId);
                if (teacherId != classSchedule.TeacherId)
                {

                    return BaseResponse.Ok("Giáo viên không thực hiện giảng dạy khóa học này", false);
                }
                var currentNote = await _unitOfWork.NoteRepository.FindBy(x => x.ClassScheduleId == model.ClassScheduleId);
                if (currentNote != null && currentNote.Any())
                {
                    await _unitOfWork.NoteRepository.BulkDelete(currentNote.ToList());
                    await _unitOfWork.SaveChange();
                }
                var noteInsert = model.NoteList.Select(x => new Note
                {
                    ClassScheduleId = model.ClassScheduleId,
                    StudentId = x.StudentId,
                    IsPresent = x.IsPresent,
                    NoteText = x.NoteText
                }).ToList();
                await _unitOfWork.NoteRepository.BulkInsert(noteInsert);
                await _unitOfWork.SaveChange();
                return BaseResponse.Ok("Cập nhật điểm danh thành công", true);
            }
            catch (Exception ex)
            {
                _logger.Error("cập nhật điểm danh lỗi: " + ex.StackTrace);
                return BaseResponse.Ok("Lỗi hệ thống", false);
            }

        }

        public async Task<BaseResponseNew<List<Note>>> GetTakeAttendance(
      string teacherId,
       int classScheduleId
       )
        {
            try
            {
                var classSchedule = await _unitOfWork.ClassScheduleRepository.Get(x => x.Id == classScheduleId);
                if (teacherId != classSchedule.TeacherId)
                {
                    return BaseResponseNew<List<Note>>.FailedMessage("Giáo viên không thực hiện giảng dạy khóa học này");
                }
                var currentNote = await _unitOfWork.NoteRepository.FindBy(x => x.ClassScheduleId == classScheduleId && x.IsDeleted == false);
                return BaseResponseNew<List<Note>>.Success(currentNote.ToList());
            }
            catch (Exception ex)
            {
                _logger.Error("cập nhật điểm danh lỗi: " + ex.StackTrace);
                return BaseResponseNew<List<Note>>.FailedMessage("Lỗi hệ thống");

            }

        }
        public async Task<BaseResponse> ImportWeeklyScheduleExcel([FromForm] ImportScheduleFormModel file)
        {
            try
            {
                // ========== VALIDATE INPUT ==========
                if (file?.File == null || file.File.Length == 0)
                    return BaseResponse.Ok("File rỗng.", false);

                if (string.IsNullOrWhiteSpace(file.ClassName))
                    return BaseResponse.Ok("Thiếu ClassName.", false);

                if (!DateTime.TryParseExact(file.startDate?.Trim(), "dd/MM/yyyy",
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out var start))
                    return BaseResponse.Ok("startDate không hợp lệ. Format đúng: dd/MM/yyyy", false);

                if (!DateTime.TryParseExact(file.endDate?.Trim(), "dd/MM/yyyy",
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out var end))
                    return BaseResponse.Ok("endDate không hợp lệ. Format đúng: dd/MM/yyyy", false);

                start = start.Date;
                end = end.Date;

                if (end < start)
                    return BaseResponse.Ok("endDate phải >= startDate.", false);

                var rangeDays = (end - start).Days + 1;
                if (rangeDays > 70)
                    return BaseResponse.Ok("Khoảng ngày tối đa 10 tuần (70 ngày).", false);

                var clss = await _unitOfWork.ClassRepository.Get(x => x.Name == file.ClassName && !x.IsDeleted);
                if (clss == null)
                    return BaseResponse.Ok("Lớp học không tồn tại", false);

                // ========== ĐỌC FILE EXCEL ==========
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                using var stream = new MemoryStream();
                await file.File.CopyToAsync(stream);
                stream.Position = 0;

                using var package = new ExcelPackage(stream);
                var ws = package.Workbook.Worksheets.FirstOrDefault();
                if (ws == null || ws.Dimension == null)
                    return BaseResponse.Ok("Worksheet rỗng.", false);

                int ColForDow(DayOfWeek dow) => dow switch
                {
                    DayOfWeek.Monday => 2, // B
                    DayOfWeek.Tuesday => 3, // C
                    DayOfWeek.Wednesday => 4, // D
                    DayOfWeek.Thursday => 5, // E
                    DayOfWeek.Friday => 6, // F
                    _ => -1 // T7, CN
                };

                var newSchedules = new List<ClassSchedule>();
                var seenKeys = new HashSet<string>();

                var rowCount = ws.Dimension.End.Row;

                for (int row = 2; row <= rowCount; row++)
                {
                    var periodText = ws.Cells[row, 1].Text?.Trim();
                    if (!int.TryParse(periodText, out int period))
                        continue;

                    for (var date = start; date <= end; date = date.AddDays(1))
                    {
                        int col = ColForDow(date.DayOfWeek);
                        if (col < 0) continue;

                        var raw = ws.Cells[row, col].Text?.Trim();
                        if (string.IsNullOrWhiteSpace(raw)) continue;

                        if (raw.Contains("[Tên Môn]", StringComparison.OrdinalIgnoreCase))
                            continue;

                        var parts = raw.Split('-', 2, StringSplitOptions.RemoveEmptyEntries);
                        if (parts.Length < 2)
                            return BaseResponse.Ok(
                                $"Sai format tại ô {ws.Cells[row, col].Address}. Đúng: 'Tên môn - email giáo viên'",
                                false);

                        string subjectName = parts[0].Trim();
                        string teacherEmail = parts[1].Trim();

                        var subject = await _unitOfWork.SubjectRepository
                            .Get(x => x.Name.Contains(subjectName) && !x.IsDeleted);
                        if (subject == null)
                            return BaseResponse.Ok(
                                $"Không tìm thấy môn '{subjectName}' tại ô {ws.Cells[row, col].Address}",
                                false);

                        var teacher = await _unitOfWork.UserRepository
                            .Get(x => x.Email == teacherEmail && !x.IsDeleted);
                        if (teacher == null)
                            return BaseResponse.Ok(
                                $"Không tìm thấy giáo viên '{teacherEmail}' tại ô {ws.Cells[row, col].Address}",
                                false);

                        var key = $"{date:yyyyMMdd}_{period}";
                        if (!seenKeys.Add(key)) continue;

                        newSchedules.Add(new ClassSchedule
                        {
                            ClassId = clss.Id,
                            Date = date,
                            Period = period,
                            SubjectId = subject.Id,
                            TeacherId = teacher.Id,
                            AcademicYear = StringHelper.GetCurrentAcademicYear(),
                            IsDeleted = false
                        });
                    }
                }

                if (newSchedules.Count == 0)
                    return BaseResponse.Ok("Không có dữ liệu hợp lệ để import.", false);

                var newDict = newSchedules
                    .GroupBy(s => $"{s.Date:yyyyMMdd}_{s.Period}")
                    .ToDictionary(g => g.Key, g => g.First());

                // ========== LẤY DỮ LIỆU CŨ TRONG DB ==========
                var existing = (await _unitOfWork.ClassScheduleRepository.FindBy(x =>
                        x.ClassId == clss.Id &&
                        x.AcademicYear == StringHelper.GetCurrentAcademicYear() &&
                        x.Date >= start && x.Date <= end &&
                        !x.IsDeleted
                    ))
                    .ToList();

                var existingDict = existing
                    .GroupBy(s => $"{s.Date:yyyyMMdd}_{s.Period}")
                    .ToDictionary(g => g.Key, g => g.First());

                var toInsert = new List<ClassSchedule>();
                var toUpdate = new List<ClassSchedule>();  // thay môn/GV hoặc soft-delete
                var toSoftDelete = new List<ClassSchedule>();  // slot chỉ có ở DB

                int sameCount = 0;
                int replaceCount = 0;
                int insertOnlyCount = 0;
                int deleteOnlyCount = 0;

                // ========== 1. So sánh Excel vs DB theo slot ==========
                foreach (var kv in newDict)
                {
                    var key = kv.Key;
                    var newSlot = kv.Value;

                    if (!existingDict.TryGetValue(key, out var oldSlot))
                    {
                        // Slot chỉ có trong Excel → insert mới
                        toInsert.Add(newSlot);
                        insertOnlyCount++;
                        continue;
                    }

                    if (oldSlot.SubjectId == newSlot.SubjectId &&
                        oldSlot.TeacherId == newSlot.TeacherId)
                    {
                        sameCount++;
                        continue;
                    }

                    // Khác môn hoặc GV → cập nhật trực tiếp (không xóa ClassSchedule)
                    oldSlot.SubjectId = newSlot.SubjectId;
                    oldSlot.TeacherId = newSlot.TeacherId;
                    oldSlot.LastUpdatedDate = DateTime.UtcNow;

                    toUpdate.Add(oldSlot);
                    replaceCount++;
                }

                // ========== 2. Slot chỉ có ở DB mà không có trong Excel → soft delete ==========
                foreach (var kv in existingDict)
                {
                    var key = kv.Key;
                    if (!newDict.ContainsKey(key))
                    {
                        var s = kv.Value;
                        s.IsDeleted = true;
                        s.LastUpdatedDate = DateTime.UtcNow;

                        toSoftDelete.Add(s);
                        deleteOnlyCount++;
                    }
                }

                if (!toInsert.Any() && !toUpdate.Any() && !toSoftDelete.Any())
                {
                    return BaseResponse.Ok("Không có thay đổi so với thời khóa biểu hiện tại.", true);
                }

                // Hợp nhất list cần update (thay môn/GV + soft delete)
                var allUpdateSchedules = toUpdate
                    .Concat(toSoftDelete)
                    .GroupBy(x => x.Id)
                    .Select(g => g.First())
                    .ToList();

                // ========== 3. Xử lý dữ liệu con cho các slot bị thay đổi / xóa ==========
                // (attendance, homework…) – dọn hết để tránh dữ liệu sai
                if (allUpdateSchedules.Any())
                {
                    var scheduleIds = allUpdateSchedules.Select(x => x.Id).ToList();

                    // 3.1. Homeworks & HomeworkSubmits
                    var homeworks = (await _unitOfWork.HomeworkRepository
                            .FindBy(h => scheduleIds.Contains(h.ClassScheduleId)))
                        .ToList(); // KHÔNG lọc IsDeleted để không sót FK

                    if (homeworks.Any())
                    {
                        var homeworkIds = homeworks.Select(h => h.Id).ToList();

                        var homeworkSubmits = (await _unitOfWork.HomeworkSubmitRepository
                                .FindBy(s => homeworkIds.Contains(s.HomeworkId)))
                            .ToList(); // KHÔNG lọc IsDeleted

                        if (homeworkSubmits.Any())
                        {
                            await _unitOfWork.HomeworkSubmitRepository.BulkDelete(homeworkSubmits);
                        }

                        await _unitOfWork.HomeworkRepository.BulkDelete(homeworks);
                    }

                    // 3.2. Notes
                    var notes = (await _unitOfWork.NoteRepository
                            .FindBy(n => scheduleIds.Contains(n.ClassScheduleId)))
                        .ToList(); // KHÔNG lọc IsDeleted

                    if (notes.Any())
                    {
                        await _unitOfWork.NoteRepository.BulkDelete(notes);
                    }

                    await _unitOfWork.SaveChange();
                }

                // ========== 4. APPLY UPDATE (thay môn/GV + soft delete) ==========
                foreach (var item in allUpdateSchedules)
                {
                    await _unitOfWork.ClassScheduleRepository.Update(item);
                }

                // ========== 5. INSERT CÁC SLOT MỚI ==========
                if (toInsert.Any())
                {
                    await _unitOfWork.ClassScheduleRepository.BulkInsert(toInsert);
                }

                await _unitOfWork.SaveChange();

                var msg =
                    $"Import thành công. Giữ nguyên {sameCount} tiết, " +
                    $"thay đổi {replaceCount} tiết, " +
                    $"thêm mới {insertOnlyCount} tiết, " +
                    $"xóa {deleteOnlyCount} tiết (soft delete).";

                return BaseResponse.Ok(msg, true);
            }
            catch (Exception ex)
            {
                _logger.Error("ImportWeeklyScheduleExcel lỗi: " + ex);
                return BaseResponse.Ok($"Import lỗi: {ex.Message}", false);
            }
        }




        public async Task<byte[]> ExportWeeklyScheduleExcelAsync(string className, string academicYear, string startDate, string endDate)
        {
            if (string.IsNullOrWhiteSpace(className)) throw new Exception("Thiếu className.");
            if (string.IsNullOrWhiteSpace(academicYear)) throw new Exception("Thiếu academicYear.");

            if (!DateTime.TryParseExact(startDate?.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var start))
                throw new Exception("startDate không hợp lệ. Format: dd/MM/yyyy");

            if (!DateTime.TryParseExact(endDate?.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var end))
                throw new Exception("endDate không hợp lệ. Format: dd/MM/yyyy");

            start = start.Date;
            end = end.Date;

            if (end < start) throw new Exception("endDate phải >= startDate.");

            var rangeDays = (end - start).Days + 1;
            if (rangeDays > 70) throw new Exception("Khoảng ngày tối đa 10 tuần (70 ngày).");

            var clss = await _unitOfWork.ClassRepository.Get(x => x.Name == className);
            if (clss == null) throw new Exception("Lớp học không tồn tại.");

            // Load schedules trong range
            var schedules = (await _unitOfWork.ClassScheduleRepository.FindBy(x =>
                x.ClassId == clss.Id &&
                x.AcademicYear == academicYear &&
                x.Date >= start && x.Date <= end &&
                !x.IsDeleted))
                .ToList();

            // Load subjects + teachers để lấy Name/Email
            var subjectIds = schedules.Select(x => x.SubjectId).Distinct().ToList();
            var teacherIds = schedules.Select(x => x.TeacherId).Distinct().ToList();

            var subjects = (await _unitOfWork.SubjectRepository.FindBy(x => subjectIds.Contains(x.Id))).ToList();
            var teachers = (await _unitOfWork.UserRepository.FindBy(x => teacherIds.Contains(x.Id))).ToList();

            var subjectMap = subjects.ToDictionary(x => x.Id, x => x.Name);
            var teacherEmailMap = teachers.ToDictionary(x => x.Id, x => x.FullName);

            // key = yyyyMMdd_period  -> cell text
            var map = schedules
                .GroupBy(s => $"{s.Date:yyyyMMdd}_{s.Period}")
                .ToDictionary(
                    g => g.Key,
                    g =>
                    {
                        var s = g.OrderBy(x => x.Id).First();
                        var subjectName = subjectMap.TryGetValue(s.SubjectId, out var sn) ? sn : "";
                        var name = teacherEmailMap.TryGetValue(s.TeacherId, out var em) ? em : "";
                        return string.IsNullOrWhiteSpace(name) ? subjectName : $"{subjectName} - {name}";
                    });

            // ===== Excel =====
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage();

            // Tính monday của tuần chứa start
            int diff = ((int)start.DayOfWeek - (int)DayOfWeek.Monday + 7) % 7;
            var weekStart = start.AddDays(-diff);

            for (var wsMonday = weekStart; wsMonday <= end; wsMonday = wsMonday.AddDays(7))
            {
                var ws = package.Workbook.Worksheets.Add($"Week_{wsMonday:yyyyMMdd}");

                BuildTemplate(ws);

                // note tuần
                var mon = wsMonday;
                var fri = wsMonday.AddDays(4);
                ws.Cells["A14:F14"].Merge = true;
                ws.Cells["A14"].Value = $"Lớp: {className} | Năm học: {academicYear} | Tuần: {mon:dd/MM/yyyy} - {fri:dd/MM/yyyy}";
                ws.Cells["A14"].Style.Font.Bold = true;

                // Map period -> row theo template
                var periodRow = new Dictionary<int, int> {
            {1,2},{2,3},{3,5},{4,6},{5,8},{6,9},{7,11},{8,12}
        };

                // B..F tương ứng Mon..Fri
                var dayCols = new (int col, DateTime date)[] {
            (2, wsMonday),           // Mon
            (3, wsMonday.AddDays(1)),// Tue
            (4, wsMonday.AddDays(2)),// Wed
            (5, wsMonday.AddDays(3)),// Thu
            (6, wsMonday.AddDays(4)) // Fri
        };

                foreach (var (period, row) in periodRow)
                {
                    foreach (var (col, date) in dayCols)
                    {
                        // nếu ngày nằm ngoài range user chọn thì để trống
                        if (date < start || date > end)
                        {
                            ws.Cells[row, col].Value = "";
                            continue;
                        }

                        var key = $"{date:yyyyMMdd}_{period}";
                        ws.Cells[row, col].Value = map.TryGetValue(key, out var v) ? v : "";
                    }
                }

                // Wrap text
                ws.Cells[2, 2, 12, 6].Style.WrapText = true;
            }

            return package.GetAsByteArray();
        }

        // ===== Template builder (giống ảnh) =====
        private static void BuildTemplate(ExcelWorksheet ws)
        {
            var headerFill = Color.FromArgb(242, 169, 0);
            var breakFill = Color.FromArgb(248, 203, 173);

            ws.Cells["A1"].Value = "Tiết";
            ws.Cells["B1"].Value = "Thứ 2";
            ws.Cells["C1"].Value = "Thứ 3";
            ws.Cells["D1"].Value = "Thứ 4";
            ws.Cells["E1"].Value = "Thứ 5";
            ws.Cells["F1"].Value = "Thứ 6";

            ws.Column(1).Width = 6;
            for (int c = 2; c <= 6; c++) ws.Column(c).Width = 35;

            using (var r = ws.Cells[1, 1, 1, 6])
            {
                r.Style.Fill.PatternType = ExcelFillStyle.Solid;
                r.Style.Fill.BackgroundColor.SetColor(headerFill);
                r.Style.Font.Bold = true;
                r.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                r.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
            }

            // period rows
            ws.Cells[2, 1].Value = 1;
            ws.Cells[3, 1].Value = 2;
            ws.Cells[5, 1].Value = 3;
            ws.Cells[6, 1].Value = 4;
            ws.Cells[8, 1].Value = 5;
            ws.Cells[9, 1].Value = 6;
            ws.Cells[11, 1].Value = 7;
            ws.Cells[12, 1].Value = 8;

            using (var a = ws.Cells[2, 1, 12, 1])
            {
                a.Style.Fill.PatternType = ExcelFillStyle.Solid;
                a.Style.Fill.BackgroundColor.SetColor(headerFill);
                a.Style.Font.Bold = true;
                a.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                a.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
            }

            AddBreakRow(ws, 4, "Ra Chơi", breakFill);
            AddBreakRow(ws, 7, "Nghỉ trưa", breakFill);
            AddBreakRow(ws, 10, "Ra Chơi", breakFill);

            using (var all = ws.Cells[1, 1, 12, 6])
            {
                all.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                all.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                all.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                all.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                all.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                all.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
            }

            ws.View.FreezePanes(2, 2);
        }

        private static void AddBreakRow(ExcelWorksheet ws, int row, string text, Color fill)
        {
            ws.Cells[row, 2, row, 6].Merge = true;
            ws.Cells[row, 2].Value = text;

            using (var r = ws.Cells[row, 1, row, 6])
            {
                r.Style.Fill.PatternType = ExcelFillStyle.Solid;
                r.Style.Fill.BackgroundColor.SetColor(fill);
                r.Style.Font.Bold = true;
                r.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                r.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
            }
            ws.Cells[row, 1].Value = "";
        }
    }
}
