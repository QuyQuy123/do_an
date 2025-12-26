using AutoMapper;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using QuestPDF.Infrastructure;
using Serilog;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Linq;
using UniversityManagement.Common;
using UniversityManagement.Common.Helpers;
using UniversityManagement.Data.Models;
using UniversityManagement.Data.UOW;
using UniversityManagement.Models;
using UniversityManagement.Models.DTOs.PagingDto;
using UniversityManagement.Models.Resources;
using UniversityManagement.Models.Score;
using static UniversityManagement.Common.Constants;
using UMLevel = UniversityManagement.Common.Level;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using UniversityManagement.Services.Reports;

namespace UniversityManagement.Services.Services
{
    public interface IScoreService
    {
        Task<BaseResponseNew<PagingResultDto<ScoreModel>>> SearchScoreAsync(string role, string userId, int classId, string year, int? subjectId, int pageIndex, int pageSize);
        Task<BaseResponse> ImportScoreFromExcel(ImportScoreExcelRequest req);
        Task<BaseResponse> ValidateScoreExcel(ImportScoreExcelRequest req);
        Task<byte[]> ExportScoreExcelAsync(string role, string userId, int classId, string year);
          Task<byte[]> ExportScoreImportTemplateAsync(string role, string userId, int classId, string year);

        Task<byte[]> ExportStudentYearEndPdfAsync(string role, string userId, int classId, string year, string? studentId);



    }   

    public class ScoreService : IScoreService
    {
        private readonly IMapper _mapper;
        private readonly ILogger _logger = Log.ForContext<ScoreService>();
        private readonly IUnitOfWork _unitOfWork;

        public ScoreService(IMapper mapper, IUnitOfWork unitOfWork)
        {
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task<byte[]> ExportStudentYearEndPdfAsync(string role, string userId, int classId, string year, string? studentId)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            var finalStudentId = await ResolveStudentIdAndAuthorizeAsync(role, userId, classId, year, studentId);
            var report = await BuildYearEndReportAsync(role, userId, classId, year, finalStudentId);

            var doc = new StudentYearEndPdfDocument(report);
            return doc.GeneratePdf();
        }

        private async Task<string> ResolveStudentIdAndAuthorizeAsync(string role, string userId, int classId, string year, string? studentId)
        {
            var classModel = await _unitOfWork.ClassRepository.Get(x => x.Id == classId);
            if (classModel == null) throw new Exception("Không tìm thấy lớp.");

            // Students in class-year
            var studentClasses = (await _unitOfWork.StudentClassRepository
                .FindBy(x => x.ClassId == classId && x.AcademicYear == year && !x.IsDeleted, "Student"))
                .ToList();

            if (!studentClasses.Any()) throw new Exception("Lớp/năm học chưa có học sinh.");

            // Parent: chỉ được export con của mình
            if (role.Contains(RoleName.Parent))
            {
                var children = await _unitOfWork.UserRepository.FindBy(x => x.ParentId == userId);
                var childIds = children.Select(x => x.Id).ToHashSet();

                var allowedIds = studentClasses.Select(x => x.StudentId).Where(id => childIds.Contains(id)).ToList();
                if (!allowedIds.Any()) throw new Exception("Phụ huynh không có học sinh thuộc lớp/năm học này.");

                if (string.IsNullOrWhiteSpace(studentId))
                {
                    if (allowedIds.Count == 1) return allowedIds[0];
                    throw new Exception("Thiếu studentId (phụ huynh có nhiều con, cần chọn học sinh).");
                }

                if (!allowedIds.Contains(studentId))
                    throw new Exception("Không có quyền export học sinh này.");

                return studentId;
            }

            // Teacher (không phải GVCN): phải có lịch dạy lớp này năm này
            if (role.Contains(RoleName.Teacher) && classModel.HomeRoomTeacherId != userId)
            {
                var mySubjectIds = (await _unitOfWork.ClassScheduleRepository.FindBy(
                        x => x.TeacherId == userId && x.AcademicYear == year && x.ClassId == classId))
                    .Select(x => x.SubjectId)
                    .Distinct()
                    .ToList();

                if (!mySubjectIds.Any())
                    throw new Exception("Giáo viên không có quyền với lớp/năm học này.");
            }

            // Admin/Teacher: bắt buộc truyền studentId
            if (string.IsNullOrWhiteSpace(studentId))
                throw new Exception("Thiếu studentId.");

            // Check student thuộc lớp/năm
            if (!studentClasses.Any(x => x.StudentId == studentId))
                throw new Exception("studentId không thuộc lớp/năm học này.");

            return studentId;
        }

        private async Task<StudentYearEndReportDto> BuildYearEndReportAsync(string role, string userId, int classId, string year, string studentId)
        {
            var classModel = await _unitOfWork.ClassRepository.Get(x => x.Id == classId);
            if (classModel == null) throw new Exception("Không tìm thấy lớp.");

            var studentClass = (await _unitOfWork.StudentClassRepository
                .FindBy(x => x.ClassId == classId && x.AcademicYear == year && x.StudentId == studentId && !x.IsDeleted, "Student"))
                .FirstOrDefault();

            if (studentClass?.Student == null) throw new Exception("Không tìm thấy học sinh trong lớp/năm học.");

            var student = studentClass.Student;

            var scores = (await _unitOfWork.ScoreRepository.FindBy(
                x => x.ClassId == classId && x.AcademicYear == year && x.StudentId == studentId,
                "Subject")).ToList();

            // Teacher không phải GVCN: chỉ lấy môn mình dạy (giống SearchScoreAsync) :contentReference[oaicite:3]{index=3}
            if (role.Contains(RoleName.Teacher) && classModel.HomeRoomTeacherId != userId)
            {
                var mySubjectIds = (await _unitOfWork.ClassScheduleRepository.FindBy(
                        x => x.TeacherId == userId && x.AcademicYear == year && x.ClassId == classId))
                    .Select(x => x.SubjectId)
                    .Distinct()
                    .ToHashSet();

                scores = scores.Where(x => mySubjectIds.Contains(x.SubjectId)).ToList();
            }

            var report = new StudentYearEndReportDto
            {
                Year = year,
                ClassName = classModel.Name ?? $"Class {classId}",
                GradeName = $"Khối {classModel.GradeId}",
                StudentId = student.Id,
                StudentName = student.FullName ?? "",
                Dob = student.DOB.ToString("dd/MM/yyyy"),
                Gender = student.Gender.GetDisplayName()
            };

            // Map nhóm môn đánh giá (có thể chỉnh theo đúng DB Subject.Name của bạn)
            var general = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "Tự chủ và tự học","Giao tiếp và hợp tác","Giải quyết vấn đề và sáng tạo","Nhận xét năng lực chung"
    };
            var special = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "Ngôn ngữ","Công nghệ","Thẩm mĩ","Thể chất","Nhận xét năng lực đặc thù"
    };
            var virtues = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "Yêu nước","Nhân ái","Chăm chỉ","Trung thực","Trách nhiệm","Nhận xét phẩm chất chủ yếu"
    };

            foreach (var s in scores.OrderBy(x => x.Subject?.Name))
            {
                var subjectName = (s.Subject?.Name ?? "").Trim();
                var isComment = s.Subject?.SubjectType == UniversityManagement.Common.SubjectType.Comment;

                if (general.Contains(subjectName))
                {
                    report.GeneralCompetencies.Add(new EvalRowDto
                    {
                        Name = subjectName,
                        Level = s.LevelNote ?? s.LevelString,
                        Comment = s.EndTwoComment ?? s.EndOneComment
                    });
                    continue;
                }

                if (special.Contains(subjectName))
                {
                    report.SpecialCompetencies.Add(new EvalRowDto
                    {
                        Name = subjectName,
                        Level = s.LevelNote ?? s.LevelString,
                        Comment = s.EndTwoComment ?? s.EndOneComment
                    });
                    continue;
                }

                if (virtues.Contains(subjectName))
                {
                    report.Virtues.Add(new EvalRowDto
                    {
                        Name = subjectName,
                        Level = s.LevelNote ?? s.LevelString,
                        Comment = s.EndTwoComment ?? s.EndOneComment
                    });
                    continue;
                }

                // Môn học
                report.Subjects.Add(new SubjectRowDto
                {
                    SubjectName = subjectName,
                    Level = isComment ? (s.LevelNote ?? s.LevelString) : s.LevelString,
                    Score = isComment ? null : s.ScoreNumber,
                    Comment1 = s.EndOneComment,
                    Comment2 = s.EndTwoComment,
                    Note = s.LevelNote
                });
            }

            return report;
        }

        public async Task<byte[]> ExportScoreImportTemplateAsync(string role, string userId, int classId, string year)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            // ===== Class =====
            var classModel = await _unitOfWork.ClassRepository.Get(x => x.Id == classId);
            if (classModel == null) throw new Exception($"Không tìm thấy lớp Id={classId}");

            // ===== Students in class + year =====
            var studentClasses = (await _unitOfWork.StudentClassRepository
                    .FindBy(x => x.ClassId == classId && x.AcademicYear == year && !x.IsDeleted, "Student"))
                .Where(x => x.Student != null)
                .ToList();

            // ===== Subjects =====
            var subjects = (await _unitOfWork.SubjectRepository.GetAll())
                .Where(x => !x.IsDeleted)
                .ToList();

            var isAdmin = role.Contains(RoleName.Admin);
            var isTeacher = role.Contains(RoleName.Teacher);

            // Teacher: chỉ lấy môn mình dạy theo schedule (kể cả GVCN)
            // Admin: giữ nguyên tất cả môn
            if (!isAdmin && isTeacher)
            {
                var mySubjectIds = (await _unitOfWork.ClassScheduleRepository.FindBy(
                        x => x.TeacherId == userId && x.AcademicYear == year && x.ClassId == classId))
                    .Select(x => x.SubjectId)
                    .Distinct()
                    .ToList();

                // Nếu muốn chặt chẽ: không có lịch dạy thì không cho export
                if (!mySubjectIds.Any())
                    throw new Exception("Bạn không có môn nào được phân công dạy trong lớp/năm học này.");

                subjects = subjects.Where(s => mySubjectIds.Contains(s.Id)).ToList();
            }

            // ===== Existing scores (để fill sẵn, sửa lại rồi import) =====
            var studentIdList = studentClasses.Select(x => x.StudentId).Distinct().ToList();
            var subjectIdListAll = subjects.Select(s => s.Id).ToList();

            var scoreList = await _unitOfWork.ScoreRepository.FindBy(
                x => x.ClassId == classId
                     && x.AcademicYear == year
                     && studentIdList.Contains(x.StudentId)
                     && subjectIdListAll.Contains(x.SubjectId),
                "Subject"
            );

            var scoreDict = scoreList.ToDictionary(x => $"{x.StudentId}|{x.SubjectId}", x => x);

            // ===== Build Excel =====
            using var package = new ExcelPackage();
            var ws = package.Workbook.Worksheets.Add("Scores");

            // Cột import đang dùng: Username, SubjectName, ScoreNumber, Level, MidOne..., EndTwo..., LevelNote... :contentReference[oaicite:5]{index=5}
            // Thêm StudentName ngay cạnh Username
            var headers = new[]
            {
        "Username", "StudentName", "SubjectName",
        "ScoreNumber", "Level",
        "MidOneScoreNumber", "MidOneLevel",
        "EndOneScoreNumber", "EndOneLevel", "EndOneComment",
        "MidTwoScoreNumber", "MidTwoLevel",
        "EndTwoScoreNumber", "EndTwoLevel", "EndTwoComment",
        "LevelNote"
    };

            for (int i = 0; i < headers.Length; i++)
            {
                ws.Cells[1, i + 1].Value = headers[i];
                ws.Cells[1, i + 1].Style.Font.Bold = true;
                ws.Cells[1, i + 1].Style.WrapText = true;

                ws.Cells[1, i + 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells[1, i + 1].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(230, 230, 230));

                ws.Cells[1, i + 1].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                ws.Cells[1, i + 1].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                ws.Cells[1, i + 1].Style.Border.Left.Style = ExcelBorderStyle.Thin;
                ws.Cells[1, i + 1].Style.Border.Right.Style = ExcelBorderStyle.Thin;
            }

            ws.View.FreezePanes(2, 1);
            ws.Cells[1, 1, 1, headers.Length].AutoFilter = true;

            // Width
            ws.Column(1).Width = 28; // Username
            ws.Column(2).Width = 28; // StudentName
            ws.Column(3).Width = 22; // SubjectName
            for (int c = 4; c <= headers.Length; c++) ws.Column(c).Width = 16;

            int row = 2;

            var students = studentClasses
                .Select(x => x.Student)
                .Where(x => x != null)
                .OrderBy(x => x.FullName)
                .ToList();

            var subjectsSorted = subjects.OrderBy(s => s.Name).ToList();

            foreach (var stu in students)
            {
                var username = (stu.UserName ?? stu.Email ?? "").Trim();
                var studentName = (stu.FullName ?? "").Trim();

                foreach (var sub in subjectsSorted)
                {
                    ws.Cells[row, 1].Value = username;
                    ws.Cells[row, 2].Value = studentName;
                    ws.Cells[row, 3].Value = sub.Name;

                    if (scoreDict.TryGetValue($"{stu.Id}|{sub.Id}", out var sc))
                    {
                        bool isComment = sub.SubjectType == Common.SubjectType.Comment;

                        if (!isComment)
                        {
                            ws.Cells[row, 4].Value = sc.ScoreNumber;
                            ws.Cells[row, 5].Value = sc.Level.ToString();      // T/H/C

                            ws.Cells[row, 6].Value = sc.MidOneScoreNumber;
                            ws.Cells[row, 7].Value = sc.MidOneLevel;

                            ws.Cells[row, 8].Value = sc.EndOneScoreNumber;
                            ws.Cells[row, 9].Value = sc.EndOneLevel;
                            ws.Cells[row, 10].Value = sc.EndOneComment;

                            ws.Cells[row, 11].Value = sc.MidTwoScoreNumber;
                            ws.Cells[row, 12].Value = sc.MidTwoLevel;

                            ws.Cells[row, 13].Value = sc.EndTwoScoreNumber;
                            ws.Cells[row, 14].Value = sc.EndTwoLevel;
                            ws.Cells[row, 15].Value = sc.EndTwoComment;
                        }
                        else
                        {
                            // Môn nhận xét: import cho phép LevelNote / EndOneComment / EndTwoComment :contentReference[oaicite:6]{index=6}
                            ws.Cells[row, 10].Value = sc.EndOneComment;
                            ws.Cells[row, 15].Value = sc.EndTwoComment;
                            ws.Cells[row, 16].Value = sc.LevelNote;
                        }
                    }

                    // border
                    using (var r = ws.Cells[row, 1, row, headers.Length])
                    {
                        r.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                        r.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                        r.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                        r.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                    }

                    row++;
                }
            }

            int lastRow = row - 1;

            // Data validation: T/H/C cho các cột Level
            void AddTHCList(int col)
            {
                if (lastRow < 2) return;
                var addr = ws.Cells[2, col, lastRow, col].Address;
                var dv = ws.DataValidations.AddListValidation(addr);
                dv.Formula.Values.Add("T");
                dv.Formula.Values.Add("H");
                dv.Formula.Values.Add("C");
                dv.AllowBlank = true;
                dv.ShowErrorMessage = true;
                dv.ErrorTitle = "Sai dữ liệu";
                dv.Error = "Chỉ nhập: T / H / C (Tốt / Khá / Đạt)";
            }

            AddTHCList(5);   // Level
            AddTHCList(7);   // MidOneLevel
            AddTHCList(9);   // EndOneLevel
            AddTHCList(12);  // MidTwoLevel
            AddTHCList(14);  // EndTwoLevel

            return package.GetAsByteArray();
        }
        public async Task<byte[]> ExportScoreExcelAsync(string role, string userId, int classId, string year)
        {
            if (classId <= 0) throw new ArgumentException("classId không hợp lệ");
            if (string.IsNullOrWhiteSpace(year)) throw new ArgumentException("year không hợp lệ");

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            var classModel = await _unitOfWork.ClassRepository.Get(x => x.Id == classId);
            if (classModel == null) throw new Exception("Không tìm thấy lớp.");

            var studentClasses = (await _unitOfWork.StudentClassRepository
                .FindBy(x => x.ClassId == classId && x.AcademicYear == year && !x.IsDeleted, "Student"))
                .Where(x => x.Student != null)
                .OrderBy(x => x.Id)
                .ToList();

            var studentIds = studentClasses.Select(x => x.StudentId).Distinct().ToList();

            var schedules = (await _unitOfWork.ClassScheduleRepository
                .FindBy(x => x.ClassId == classId && x.AcademicYear == year))
                .ToList();

            var subjectIdSet = schedules.Select(x => x.SubjectId).Distinct().ToHashSet();

            var existScores = (await _unitOfWork.ScoreRepository.FindBy(
                x => x.ClassId == classId && x.AcademicYear == year && studentIds.Contains(x.StudentId),
                "Subject"))
                .ToList();

            foreach (var sid in existScores.Select(x => x.SubjectId).Distinct())
                subjectIdSet.Add(sid);

            if (role.Contains(RoleName.Teacher) && classModel.HomeRoomTeacherId != userId)
            {
                var mySubjectIds = schedules
                    .Where(x => x.TeacherId == userId)
                    .Select(x => x.SubjectId)
                    .Distinct()
                    .ToHashSet();

                subjectIdSet = mySubjectIds;
                existScores = existScores.Where(x => subjectIdSet.Contains(x.SubjectId)).ToList();
            }

            var subjects = (await _unitOfWork.SubjectRepository.GetAll())
                .Where(s => !s.IsDeleted && subjectIdSet.Contains(s.Id))
                .OrderBy(s => s.Id)
                .ToList();

            var scoreDict = existScores.ToDictionary(x => $"{x.StudentId}|{x.SubjectId}", x => x);

            using var package = new ExcelPackage();

            // =========================
            // Sheet 1: Tổng quan
            // =========================
            var wsOv = package.Workbook.Worksheets.Add("Tổng quan");

            int r1 = 1, r2 = 2;

            // 3 cột đầu (không có Username nữa)
            wsOv.Cells[r1, 1, r2, 1].Merge = true;
            wsOv.Cells[r1, 1].Value = "Họ và tên";

            wsOv.Cells[r1, 2, r2, 2].Merge = true;
            wsOv.Cells[r1, 2].Value = "Ngày sinh";

            wsOv.Cells[r1, 3, r2, 3].Merge = true;
            wsOv.Cells[r1, 3].Value = "Giới tính";

            int col = 4; // bắt đầu môn từ cột 4
            foreach (var subj in subjects)
            {
                bool isComment = subj.SubjectType == Common.SubjectType.Comment;
                int span = isComment ? 1 : 2;

                wsOv.Cells[r1, col, r1, col + span - 1].Merge = true;
                wsOv.Cells[r1, col].Value = subj.Name;

                if (isComment)
                {
                    wsOv.Cells[r2, col].Value = "Nhận xét";
                }
                else
                {
                    wsOv.Cells[r2, col].Value = "Mức đạt";
                    wsOv.Cells[r2, col + 1].Value = "Điểm";
                }

                col += span;
            }

            int lastColOv = col - 1;

            using (var range = wsOv.Cells[r1, 1, r2, lastColOv])
            {
                range.Style.Font.Bold = true;
                range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                range.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                range.Style.WrapText = true;

                range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(230, 230, 230));

                range.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                range.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                range.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                range.Style.Border.Right.Style = ExcelBorderStyle.Thin;
            }

            wsOv.Row(1).Height = 26;
            wsOv.Row(2).Height = 22;
            wsOv.View.FreezePanes(3, 1);

            int row = 3;
            foreach (var sc in studentClasses)
            {
                var student = sc.Student;

                wsOv.Cells[row, 1].Value = student.FullName;
                wsOv.Cells[row, 2].Value = student.DOB.ToString("dd/MM/yyyy");
                wsOv.Cells[row, 3].Value = student.Gender.GetDisplayName();

                int cData = 4;
                foreach (var subj in subjects)
                {
                    var key = $"{student.Id}|{subj.Id}";
                    scoreDict.TryGetValue(key, out var s);

                    bool isComment = subj.SubjectType == Common.SubjectType.Comment;
                    if (isComment)
                    {
                        wsOv.Cells[row, cData].Value = s?.LevelNote ?? s?.EndOneComment ?? s?.EndTwoComment ?? "";
                        cData += 1;
                    }
                    else
                    {
                        wsOv.Cells[row, cData].Value = s?.LevelString ?? "";
                        wsOv.Cells[row, cData + 1].Value = (s == null ? null : (object)s.ScoreNumber);
                        cData += 2;
                    }
                }

                row++;
            }

            int lastRowOv = row - 1;
            if (lastRowOv >= 3)
            {
                using (var range = wsOv.Cells[3, 1, lastRowOv, lastColOv])
                {
                    range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    range.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    range.Style.WrapText = true;

                    range.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    range.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                    range.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                    range.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                }
            }

            wsOv.Column(1).Width = 22;
            wsOv.Column(2).Width = 12;
            wsOv.Column(3).Width = 10;
            for (int cW = 4; cW <= lastColOv; cW++) wsOv.Column(cW).Width = 10;

            // ==================================
            // Sheet 2: Scores (để import lại)
            // ==================================
            var ws = package.Workbook.Worksheets.Add("Scores");

            // Row 1: EN (phục vụ import) - sẽ ẩn
            var headersEn = new[]
            {
        "StudentName","StudentDob","StudentGender","SubjectName",
        "ScoreNumber","Level",
        "MidOneScoreNumber","MidOneLevel",
        "EndOneScoreNumber","EndOneLevel","EndOneComment",
        "MidTwoScoreNumber","MidTwoLevel",
        "EndTwoScoreNumber","EndTwoLevel","EndTwoComment",
        "LevelNote"
    };

            // Row 2: VI (hiển thị)
            var headersVi = new[]
            {
        "Họ và tên","Ngày sinh","Giới tính","Tên môn",
        "Điểm KTĐK","Mức đạt",
        "Giữa kỳ 1 - Điểm","Giữa kỳ 1 - Mức đạt",
        "Cuối HK1 - Điểm","Cuối HK1 - Mức đạt","Cuối HK1 - Nhận xét",
        "Giữa kỳ 2 - Điểm","Giữa kỳ 2 - Mức đạt",
        "Cuối HK2 - Điểm","Cuối HK2 - Mức đạt","Cuối HK2 - Nhận xét",
        "Nhận xét chung"
    };

            for (int i = 0; i < headersEn.Length; i++)
            {
                ws.Cells[1, i + 1].Value = headersEn[i];
                ws.Cells[2, i + 1].Value = headersVi[i];

                ws.Cells[1, i + 1].Style.Font.Bold = true;
                ws.Cells[2, i + 1].Style.Font.Bold = true;

                ws.Cells[1, i + 1].Style.WrapText = true;
                ws.Cells[2, i + 1].Style.WrapText = true;
            }

            ws.Row(1).Hidden = true;
            ws.View.FreezePanes(3, 1);

            using (var range = ws.Cells[2, 1, 2, headersEn.Length])
            {
                range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                range.Style.VerticalAlignment = ExcelVerticalAlignment.Center;

                range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(230, 230, 230));

                range.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                range.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                range.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                range.Style.Border.Right.Style = ExcelBorderStyle.Thin;
            }
            ws.Row(2).Height = 22;

            int rr = 3;
            foreach (var sc in studentClasses.OrderBy(x => x.Student.FullName))
            {
                var student = sc.Student;

                foreach (var subj in subjects)
                {
                    var key = $"{student.Id}|{subj.Id}";
                    scoreDict.TryGetValue(key, out var s);

                    ws.Cells[rr, 1].Value = student.FullName;
                    ws.Cells[rr, 2].Value = student.DOB.ToString("dd/MM/yyyy");
                    ws.Cells[rr, 3].Value = student.Gender.GetDisplayName();
                    ws.Cells[rr, 4].Value = subj.Name;

                    bool isComment = subj.SubjectType == Common.SubjectType.Comment;

                    if (s != null)
                    {
                        if (!isComment)
                        {
                            ws.Cells[rr, 5].Value = s.ScoreNumber;
                            ws.Cells[rr, 6].Value = s.LevelString;

                            ws.Cells[rr, 7].Value = s.MidOneScoreNumber;
                            ws.Cells[rr, 8].Value = s.MidOneLevel;

                            ws.Cells[rr, 9].Value = s.EndOneScoreNumber;
                            ws.Cells[rr, 10].Value = s.EndOneLevel;
                            ws.Cells[rr, 11].Value = s.EndOneComment;

                            ws.Cells[rr, 12].Value = s.MidTwoScoreNumber;
                            ws.Cells[rr, 13].Value = s.MidTwoLevel;

                            ws.Cells[rr, 14].Value = s.EndTwoScoreNumber;
                            ws.Cells[rr, 15].Value = s.EndTwoLevel;
                            ws.Cells[rr, 16].Value = s.EndTwoComment;
                        }
                        else
                        {
                            ws.Cells[rr, 11].Value = s.EndOneComment;
                            ws.Cells[rr, 16].Value = s.EndTwoComment;
                            ws.Cells[rr, 17].Value = s.LevelNote;
                        }
                    }

                    rr++;
                }
            }

            int lastRowScores = rr - 1;
            if (lastRowScores >= 3)
            {
                using (var range = ws.Cells[3, 1, lastRowScores, headersEn.Length])
                {
                    range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    range.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    range.Style.WrapText = true;

                    range.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    range.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                    range.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                    range.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                }
            }

            ws.Column(1).Width = 22;
            ws.Column(2).Width = 12;
            ws.Column(3).Width = 10;
            ws.Column(4).Width = 18;
            for (int i = 5; i <= headersEn.Length; i++) ws.Column(i).Width = 14;

            return package.GetAsByteArray();
        }



        public async Task<BaseResponseNew<PagingResultDto<ScoreModel>>> SearchScoreAsync(
            string role, string userId, int classId, string year, int? subjectId, int pageIndex, int pageSize)
        {
            try
            {
                var classModel = await _unitOfWork.ClassRepository.Get(x => x.Id == classId);

                // Dòng 719 trong ScoreService.cs
                var studentList = (await _unitOfWork.StudentClassRepository
                    .FindBy(x => x.ClassId == classId && x.AcademicYear == year && !x.IsDeleted, "Student"))
                    .OrderBy(x => x.Id)
                    .ToList();

                if (role.Contains(RoleName.Parent))
                {
                    var studentByParentList = await _unitOfWork.UserRepository.FindBy(x => x.ParentId == userId);
                    var studentIdByParentList = studentByParentList.Select(x => x.Id).ToList();
                    studentList = studentList.Where(x => studentIdByParentList.Contains(x.StudentId)).ToList();
                }

                var studentIdList = studentList.Select(x => x.StudentId).ToList();

                var scoreList = (await _unitOfWork.ScoreRepository.FindBy(
                    x => studentIdList.Contains(x.StudentId) && x.ClassId == classId && x.AcademicYear == year && !x.IsDeleted,
                    "Subject")).ToList();

                if (role.Contains(RoleName.Teacher))
                {
                    if (classModel.HomeRoomTeacherId != userId)
                    {
                        var subjectIdListWLTeacher = (await _unitOfWork.ClassScheduleRepository.FindBy(
                            x => x.TeacherId == userId && x.AcademicYear == year && x.ClassId == classId))
                            .Select(x => x.SubjectId)
                            .ToList();

                        scoreList = scoreList.Where(x => subjectIdListWLTeacher.Contains(x.SubjectId)).ToList();
                    }
                }

                if (subjectId != null)
                {
                    scoreList = scoreList.Where(x => x.SubjectId == subjectId).ToList();
                }

                var studentScoreList = new List<ScoreModel>();
                foreach (var student in studentList.ToList())
                {
                    var scoreModel = new ScoreModel
                    {
                        StudentId = student.Student.Id,
                        StudentName = student.Student.FullName,
                        StudentDob = student.Student.DOB.ToString("dd/MM/yyyy"),
                        StudentGender = student.Student.Gender.GetDisplayName(),

                        StudentScoreModels = scoreList
                            .Where(x => x.StudentId == student.StudentId)
                            .Select(x => new StudentScoreModel
                            {
                                SubjectId = x.SubjectId,
                                SubjectName = x.Subject.Name,
                                ScoreNumber = x.ScoreNumber,
                                Level = x.Subject.SubjectType != Common.SubjectType.Comment ? x.LevelString : x.LevelNote,

                                MidOneScoreNumber = x.MidOneScoreNumber,
                                MidOneLevel = x.MidOneLevel,
                                EndOneScoreNumber = x.EndOneScoreNumber,
                                EndOneLevel = x.EndOneLevel,
                                EndOneComment = x.EndOneComment,

                                MidTwoScoreNumber = x.MidTwoScoreNumber,
                                MidTwoLevel = x.MidTwoLevel,
                                EndTwoScoreNumber = x.EndTwoScoreNumber,
                                EndTwoLevel = x.EndTwoLevel,
                                EndTwoComment = x.EndTwoComment,
                            })
                            .ToList()
                    };

                    studentScoreList.Add(scoreModel);
                }

                var page = studentScoreList.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
                return BaseResponseNew<PagingResultDto<ScoreModel>>.Success(new PagingResultDto<ScoreModel>(studentScoreList.Count(), page));
            }
            catch (Exception ex)
            {
                _logger.Error(Messages.FAQGetFail, ex);
                throw new ApplicationException(Messages.FAQGetFail);
            }
        }

        // ==============================
        // IMPORT (THEO SubjectName)
        // ==============================
        public async Task<BaseResponse> ImportScoreFromExcel(ImportScoreExcelRequest req)
        {
            var errors = new List<ExcelCellErrorDto>();
            int inserted = 0, updated = 0, skipped = 0;

            try
            {
                if (req.File == null || req.File.Length == 0)
                    return BaseResponse.Ok("File rỗng.", false);

                if (req.ClassId == null || req.ClassId <= 0)
                    return BaseResponse.Ok("Thiếu ClassId (hãy chọn lớp trong form).", false);

                var year = (req.AcademicYear ?? "").Trim();
                if (string.IsNullOrWhiteSpace(year))
                    return BaseResponse.Ok("Thiếu AcademicYear (vd: 2024-2025).", false);

                int classId = req.ClassId.Value;

                using var ms = new MemoryStream();
                await req.File.CopyToAsync(ms);
                ms.Position = 0;
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                using var package = OpenExcelPackageSafe(ms);

                var ws = package.Workbook.Worksheets
                    .FirstOrDefault(x => string.Equals(x.Name, "Scores", StringComparison.OrdinalIgnoreCase))
                    ?? package.Workbook.Worksheets.FirstOrDefault();

                if (ws == null) return BaseResponse.Ok("Không có worksheet.", false);

                // =========================
                // HEADER
                // =========================
                int headerRow = 1;

                // Support trường hợp người dùng chèn thêm 1 dòng ở trên
                int colUsername = FindHeaderColAny(ws, headerRow, "Username");
                int colSubject = FindHeaderColAny(ws, headerRow, "SubjectName", "Subject", "Subject Name");

                if (colUsername == 0 && colSubject == 0)
                {
                    // thử lại row 2
                    headerRow = 2;
                    colUsername = FindHeaderColAny(ws, headerRow, "Username");
                    colSubject = FindHeaderColAny(ws, headerRow, "SubjectName", "Subject", "Subject Name");
                }

                int colStudentName = FindHeaderColAny(ws, headerRow, "StudentName", "Student Name", "FullName", "Họ và tên");

                int colScore = FindHeaderColAny(ws, headerRow, "ScoreNumber");
                int colLevel = FindHeaderColAny(ws, headerRow, "Level");

                int colM1Score = FindHeaderColAny(ws, headerRow, "MidOneScoreNumber");
                int colM1Level = FindHeaderColAny(ws, headerRow, "MidOneLevel");
                int colE1Score = FindHeaderColAny(ws, headerRow, "EndOneScoreNumber");
                int colE1Level = FindHeaderColAny(ws, headerRow, "EndOneLevel");
                int colE1Cmt = FindHeaderColAny(ws, headerRow, "EndOneComment");

                int colM2Score = FindHeaderColAny(ws, headerRow, "MidTwoScoreNumber");
                int colM2Level = FindHeaderColAny(ws, headerRow, "MidTwoLevel");
                int colE2Score = FindHeaderColAny(ws, headerRow, "EndTwoScoreNumber");
                int colE2Level = FindHeaderColAny(ws, headerRow, "EndTwoLevel");
                int colE2Cmt = FindHeaderColAny(ws, headerRow, "EndTwoComment");

                int colLevelNote = FindHeaderColAny(ws, headerRow, "LevelNote");

                // Bắt buộc: SubjectName và (Username hoặc StudentName)
                if (colSubject == 0)
                    return BaseResponse.Ok("File thiếu cột bắt buộc: SubjectName.", false);

                if (colUsername == 0 && colStudentName == 0)
                    return BaseResponse.Ok("File thiếu cột định danh học sinh: Username hoặc StudentName.", false);

                // =========================
                // SUBJECTS
                // =========================
                var subjects = (await _unitOfWork.SubjectRepository.GetAll())
                    .Where(x => !x.IsDeleted)
                    .ToList();

                var subjectGroups = subjects
                    .GroupBy(x => Normalize(x.Name), StringComparer.OrdinalIgnoreCase)
                    .ToDictionary(g => g.Key, g => g.ToList(), StringComparer.OrdinalIgnoreCase);

                // =========================
                // STUDENTS (class-year)
                // =========================
                var studentClasses = (await _unitOfWork.StudentClassRepository
                    .FindBy(x => x.ClassId == classId && x.AcademicYear == year && !x.IsDeleted, "Student"))
                    .ToList();

                var studentByUsername = studentClasses
                    .Where(x => x.Student != null)
                    .GroupBy(x => (x.Student.UserName ?? x.Student.Email ?? "").Trim(), StringComparer.OrdinalIgnoreCase)
                    .ToDictionary(g => g.Key, g => g.First().Student, StringComparer.OrdinalIgnoreCase);

                // fallback theo StudentName (chỉ dùng khi Username thiếu/sai)
                var studentsByName = studentClasses
                    .Where(x => x.Student != null)
                    .GroupBy(x => Normalize(x.Student.FullName), StringComparer.OrdinalIgnoreCase)
                    .ToDictionary(g => g.Key, g => g.Select(z => z.Student).ToList(), StringComparer.OrdinalIgnoreCase);

                // =========================
                // EXIST SCORES
                // =========================
                var studentIds = studentClasses.Select(x => x.StudentId).Distinct().ToList();
                var existScores = (await _unitOfWork.ScoreRepository
                    .FindBy(x => x.ClassId == classId && x.AcademicYear == year && studentIds.Contains(x.StudentId)))
                    .ToList();

                var scoreDict = existScores.ToDictionary(x => $"{x.StudentId}|{x.SubjectId}", x => x);

                string actor = string.IsNullOrWhiteSpace(req.ActorUserId) ? "IMPORT_EXCEL" : req.ActorUserId;

                // helper resolve student
                bool TryResolveStudent(string username, string studentName, out User student, out string usedKey, out ExcelCellErrorDto err)
                {
                    student = null;
                    usedKey = username;
                    err = null;

                    // 1) ưu tiên Username
                    if (!string.IsNullOrWhiteSpace(username) && studentByUsername.TryGetValue(username.Trim(), out student))
                        return true;

                    // 2) fallback theo StudentName (nếu có)
                    if (!string.IsNullOrWhiteSpace(studentName))
                    {
                        var k = Normalize(studentName);
                        if (studentsByName.TryGetValue(k, out var list) && list != null && list.Count == 1)
                        {
                            student = list[0];
                            usedKey = (student.UserName ?? student.Email ?? student.Id)?.ToString();
                            return true;
                        }

                        if (studentsByName.TryGetValue(k, out var dupList) && dupList != null && dupList.Count > 1)
                        {
                            err = CellErr(ws, -1, colStudentName, "StudentName", studentName, "Trùng StudentName trong lớp/năm học. Hãy dùng Username để import.");
                            return false;
                        }

                        err = CellErr(ws, -1, colStudentName, "StudentName", studentName, "Không tìm thấy học sinh theo StudentName trong lớp/năm học.");
                        return false;
                    }

                    // 3) không có dữ liệu định danh
                    err = CellErr(ws, -1, colUsername > 0 ? colUsername : colStudentName, "Username", username ?? "", "Thiếu Username/StudentName.");
                    return false;
                }

                var lastRow = ws.Dimension?.End.Row ?? 0;
                for (int row = headerRow + 1; row <= lastRow; row++)
                {
                    var username = GetText(ws, row, colUsername);
                    var studentName = GetText(ws, row, colStudentName);
                    var subjectName = GetText(ws, row, colSubject);

                    // stop nếu dòng trống
                    if (string.IsNullOrWhiteSpace(username) && string.IsNullOrWhiteSpace(studentName) && string.IsNullOrWhiteSpace(subjectName))
                        break;

                    if (string.IsNullOrWhiteSpace(subjectName))
                    {
                        errors.Add(CellErr(ws, row, colSubject, "SubjectName", "", "Thiếu SubjectName.", username));
                        continue;
                    }

                    if (!TryResolveStudent(username, studentName, out var student, out var usedKey, out var resolveErr))
                    {
                        if (resolveErr != null)
                        {
                            // gán đúng row vào err
                            resolveErr.Row = row;
                            resolveErr.Sheet = ws.Name;
                            errors.Add(resolveErr);
                        }
                        continue;
                    }

                    var scoreRaw = GetText(ws, row, colScore);
                    var levelRaw = GetText(ws, row, colLevel);

                    var m1ScoreRaw = GetText(ws, row, colM1Score);
                    var m1LevelRaw = GetText(ws, row, colM1Level);
                    var e1ScoreRaw = GetText(ws, row, colE1Score);
                    var e1LevelRaw = GetText(ws, row, colE1Level);
                    var e1CmtRaw = GetText(ws, row, colE1Cmt);

                    var m2ScoreRaw = GetText(ws, row, colM2Score);
                    var m2LevelRaw = GetText(ws, row, colM2Level);
                    var e2ScoreRaw = GetText(ws, row, colE2Score);
                    var e2LevelRaw = GetText(ws, row, colE2Level);
                    var e2CmtRaw = GetText(ws, row, colE2Cmt);

                    var levelNoteRaw = GetText(ws, row, colLevelNote);

                    if (AllBlank(scoreRaw, levelRaw, m1ScoreRaw, m1LevelRaw, e1ScoreRaw, e1LevelRaw, e1CmtRaw,
                                m2ScoreRaw, m2LevelRaw, e2ScoreRaw, e2LevelRaw, e2CmtRaw, levelNoteRaw))
                    {
                        skipped++;
                        continue;
                    }

                    bool wantsScore = HasAnyScore(scoreRaw, m1ScoreRaw, e1ScoreRaw, m2ScoreRaw, e2ScoreRaw);

                    var subject = ResolveSubjectByName(subjectGroups, subjectName, wantsScore);
                    if (subject == null)
                    {
                        errors.Add(CellErr(ws, row, colSubject, "SubjectName", subjectName, "Không tìm thấy môn trong DB theo tên/alias.", usedKey));
                        continue;
                    }

                    bool isComment = subject.SubjectType == Common.SubjectType.Comment;

                    if (!isComment)
                    {
                        ValidatePair(errors, ws, row, colScore, colLevel, "ScoreNumber", "Level", scoreRaw, levelRaw, usedKey);
                        ValidatePair(errors, ws, row, colM1Score, colM1Level, "MidOneScoreNumber", "MidOneLevel", m1ScoreRaw, m1LevelRaw, usedKey);
                        ValidatePair(errors, ws, row, colE1Score, colE1Level, "EndOneScoreNumber", "EndOneLevel", e1ScoreRaw, e1LevelRaw, usedKey);
                        ValidatePair(errors, ws, row, colM2Score, colM2Level, "MidTwoScoreNumber", "MidTwoLevel", m2ScoreRaw, m2LevelRaw, usedKey);
                        ValidatePair(errors, ws, row, colE2Score, colE2Level, "EndTwoScoreNumber", "EndTwoLevel", e2ScoreRaw, e2LevelRaw, usedKey);

                        if (errors.Any(e => e.Row == row)) continue;
                    }
                    else
                    {
                        if (AllBlank(levelNoteRaw, e1CmtRaw, e2CmtRaw))
                        {
                            errors.Add(CellErr(ws, row, colLevelNote > 0 ? colLevelNote : colE1Cmt, "LevelNote", levelNoteRaw,
                                "Môn dạng nhận xét: cần nhập LevelNote hoặc EndOneComment/EndTwoComment.", usedKey));
                            continue;
                        }
                    }

                    decimal? scoreNum = TryParseDecimalNullable(scoreRaw);
                    decimal? m1Score = TryParseDecimalNullable(m1ScoreRaw);
                    decimal? e1Score = TryParseDecimalNullable(e1ScoreRaw);
                    decimal? m2Score = TryParseDecimalNullable(m2ScoreRaw);
                    decimal? e2Score = TryParseDecimalNullable(e2ScoreRaw);

                    UMLevel? mainLevelEnum = isComment ? UMLevel.C : TryParseLevelEnumNullable(levelRaw);
                    string m1LevelCode = isComment ? null : TryParseLevelCodeNullable(m1LevelRaw);
                    string e1LevelCode = isComment ? null : TryParseLevelCodeNullable(e1LevelRaw);
                    string m2LevelCode = isComment ? null : TryParseLevelCodeNullable(m2LevelRaw);
                    string e2LevelCode = isComment ? null : TryParseLevelCodeNullable(e2LevelRaw);

                    var key = $"{student.Id}|{subject.Id}";
                    if (scoreDict.TryGetValue(key, out var exist))
                    {
                        if (!req.DryRun)
                        {
                            exist.ClassId = classId;
                            exist.AcademicYear = year;
                            exist.SubjectId = subject.Id;
                            exist.StudentId = student.Id;

                            exist.LastUpdatedDate = DateTime.UtcNow;
                            exist.LastUpdatedBy = actor;

                            if (!string.IsNullOrWhiteSpace(scoreRaw) && scoreNum.HasValue) exist.ScoreNumber = scoreNum.Value;
                            if (!string.IsNullOrWhiteSpace(levelRaw) && !isComment && mainLevelEnum.HasValue) exist.Level = mainLevelEnum.Value;

                            if (!string.IsNullOrWhiteSpace(m1ScoreRaw) && m1Score.HasValue) exist.MidOneScoreNumber = m1Score.Value;
                            if (!string.IsNullOrWhiteSpace(m1LevelRaw) && !isComment) exist.MidOneLevel = m1LevelCode;

                            if (!string.IsNullOrWhiteSpace(e1ScoreRaw) && e1Score.HasValue) exist.EndOneScoreNumber = e1Score.Value;
                            if (!string.IsNullOrWhiteSpace(e1LevelRaw) && !isComment) exist.EndOneLevel = e1LevelCode;
                            if (!string.IsNullOrWhiteSpace(e1CmtRaw)) exist.EndOneComment = e1CmtRaw;

                            if (!string.IsNullOrWhiteSpace(m2ScoreRaw) && m2Score.HasValue) exist.MidTwoScoreNumber = m2Score.Value;
                            if (!string.IsNullOrWhiteSpace(m2LevelRaw) && !isComment) exist.MidTwoLevel = m2LevelCode;

                            if (!string.IsNullOrWhiteSpace(e2ScoreRaw) && e2Score.HasValue) exist.EndTwoScoreNumber = e2Score.Value;
                            if (!string.IsNullOrWhiteSpace(e2LevelRaw) && !isComment) exist.EndTwoLevel = e2LevelCode;
                            if (!string.IsNullOrWhiteSpace(e2CmtRaw)) exist.EndTwoComment = e2CmtRaw;

                            if (!string.IsNullOrWhiteSpace(levelNoteRaw)) exist.LevelNote = levelNoteRaw;
                            if (isComment) exist.Level = UMLevel.C;

                            await _unitOfWork.ScoreRepository.Update(exist);
                        }
                        updated++;
                    }
                    else
                    {
                        if (!req.DryRun)
                        {
                            var now = DateTime.UtcNow;
                            var s = new Score
                            {
                                ClassId = classId,
                                AcademicYear = year,
                                SubjectId = subject.Id,
                                StudentId = student.Id,

                                CreatedDate = now,
                                CreatedBy = actor,
                                LastUpdatedDate = now,
                                LastUpdatedBy = actor,
                                IsDeleted = false,

                                ScoreNumber = scoreNum ?? 0,
                                Level = isComment ? UMLevel.C : (mainLevelEnum ?? UMLevel.C),

                                MidOneScoreNumber = m1Score ?? 0,
                                MidTwoScoreNumber = m2Score ?? 0,
                                EndOneScoreNumber = e1Score ?? 0,
                                EndTwoScoreNumber = e2Score ?? 0,

                                MidOneLevel = m1LevelCode,
                                MidTwoLevel = m2LevelCode,
                                EndOneLevel = e1LevelCode,
                                EndTwoLevel = e2LevelCode,

                                EndOneComment = e1CmtRaw,
                                EndTwoComment = e2CmtRaw,
                                LevelNote = levelNoteRaw,
                            };

                            await _unitOfWork.ScoreRepository.Add(s);
                            scoreDict[key] = s;
                        }
                        inserted++;
                    }
                }

                if (!req.DryRun)
                    await _unitOfWork.SaveChange();

                return BaseResponse.Ok(new
                {
                    DryRun = req.DryRun,
                    ClassId = classId,
                    AcademicYear = year,
                    Inserted = inserted,
                    Updated = updated,
                    Skipped = skipped,
                    ErrorCount = errors.Count,
                    Errors = errors.Take(500)
                }, errors.Count == 0, errors.Count == 0 ? "Import điểm thành công" : "Import xong nhưng có lỗi (xem Errors).");
            }
            catch (Exception ex)
            {
                return BaseResponse.Ok("Import thất bại: " + ex.Message, false);
            }
        }


        // ==============================
        // VALIDATE (THEO SubjectName)
        // ==============================
        public async Task<BaseResponse> ValidateScoreExcel(ImportScoreExcelRequest req)
        {
            var errors = new List<ExcelCellErrorDto>();
            int wouldInsert = 0, wouldUpdate = 0, wouldSkip = 0;

            try
            {
                if (req.File == null || req.File.Length == 0)
                    return BaseResponse.Ok("File rỗng.", false);

                if (req.ClassId == null || req.ClassId <= 0)
                    return BaseResponse.Ok("Thiếu ClassId (hãy chọn lớp trong form).", false);

                var year = (req.AcademicYear ?? "").Trim();
                if (string.IsNullOrWhiteSpace(year))
                    return BaseResponse.Ok("Thiếu AcademicYear (vd: 2024-2025).", false);

                int classId = req.ClassId.Value;

                using var ms = new MemoryStream();
                await req.File.CopyToAsync(ms);
                ms.Position = 0;
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                using var package = OpenExcelPackageSafe(ms);

                var ws = package.Workbook.Worksheets
                    .FirstOrDefault(x => string.Equals(x.Name, "Scores", StringComparison.OrdinalIgnoreCase))
                    ?? package.Workbook.Worksheets.FirstOrDefault();

                if (ws == null) return BaseResponse.Ok("Không có worksheet.", false);

                const int headerRow = 1;
                int colUsername = FindHeaderColAny(ws, headerRow, "Username");
                int colSubject = FindHeaderColAny(ws, headerRow, "SubjectName", "Subject", "Subject Name");

                int colScore = FindHeaderColAny(ws, headerRow, "ScoreNumber");
                int colLevel = FindHeaderColAny(ws, headerRow, "Level");

                int colM1Score = FindHeaderColAny(ws, headerRow, "MidOneScoreNumber");
                int colM1Level = FindHeaderColAny(ws, headerRow, "MidOneLevel");
                int colE1Score = FindHeaderColAny(ws, headerRow, "EndOneScoreNumber");
                int colE1Level = FindHeaderColAny(ws, headerRow, "EndOneLevel");
                int colE1Cmt = FindHeaderColAny(ws, headerRow, "EndOneComment");

                int colM2Score = FindHeaderColAny(ws, headerRow, "MidTwoScoreNumber");
                int colM2Level = FindHeaderColAny(ws, headerRow, "MidTwoLevel");
                int colE2Score = FindHeaderColAny(ws, headerRow, "EndTwoScoreNumber");
                int colE2Level = FindHeaderColAny(ws, headerRow, "EndTwoLevel");
                int colE2Cmt = FindHeaderColAny(ws, headerRow, "EndTwoComment");

                int colLevelNote = FindHeaderColAny(ws, headerRow, "LevelNote");

                if (colUsername == 0 || colSubject == 0)
                    return BaseResponse.Ok("File thiếu cột bắt buộc: Username / SubjectName.", false);

                // Subjects
                var subjects = (await _unitOfWork.SubjectRepository.GetAll())
                    .Where(x => !x.IsDeleted)
                    .ToList();

                var subjectGroups = subjects
                    .GroupBy(x => Normalize(x.Name), StringComparer.OrdinalIgnoreCase)
                    .ToDictionary(g => g.Key, g => g.ToList(), StringComparer.OrdinalIgnoreCase);

                // Students
                var studentClasses = (await _unitOfWork.StudentClassRepository
                    .FindBy(x => x.ClassId == classId && x.AcademicYear == year && !x.IsDeleted, "Student"))
                    .ToList();

                var studentByUsername = studentClasses
                    .Where(x => x.Student != null)
                    .GroupBy(x => (x.Student.UserName ?? x.Student.Email ?? "").Trim(), StringComparer.OrdinalIgnoreCase)
                    .ToDictionary(g => g.Key, g => g.First().Student, StringComparer.OrdinalIgnoreCase);

                // Existing scores
                var studentIds = studentClasses.Select(x => x.StudentId).Distinct().ToList();
                var existScores = (await _unitOfWork.ScoreRepository
                    .FindBy(x => x.ClassId == classId && x.AcademicYear == year && studentIds.Contains(x.StudentId)))
                    .ToList();

                var scoreDict = existScores.ToDictionary(x => $"{x.StudentId}|{x.SubjectId}", x => x);

                var lastRow = ws.Dimension?.End.Row ?? 0;
                for (int row = 2; row <= lastRow; row++)
                {
                    var username = GetText(ws, row, colUsername);
                    var subjectName = GetText(ws, row, colSubject);

                    if (string.IsNullOrWhiteSpace(username) && string.IsNullOrWhiteSpace(subjectName))
                        break;

                    if (string.IsNullOrWhiteSpace(username))
                    {
                        errors.Add(CellErr(ws, row, colUsername, "Username", "", "Thiếu Username."));
                        continue;
                    }
                    if (string.IsNullOrWhiteSpace(subjectName))
                    {
                        errors.Add(CellErr(ws, row, colSubject, "SubjectName", "", "Thiếu SubjectName.", username));
                        continue;
                    }

                    if (!studentByUsername.TryGetValue(username, out var student))
                    {
                        errors.Add(CellErr(ws, row, colUsername, "Username", username, "Username không thuộc lớp/năm học (StudentClass không có).", username));
                        continue;
                    }

                    var scoreRaw = GetText(ws, row, colScore);
                    var levelRaw = GetText(ws, row, colLevel);

                    var m1ScoreRaw = GetText(ws, row, colM1Score);
                    var m1LevelRaw = GetText(ws, row, colM1Level);
                    var e1ScoreRaw = GetText(ws, row, colE1Score);
                    var e1LevelRaw = GetText(ws, row, colE1Level);
                    var e1CmtRaw = GetText(ws, row, colE1Cmt);

                    var m2ScoreRaw = GetText(ws, row, colM2Score);
                    var m2LevelRaw = GetText(ws, row, colM2Level);
                    var e2ScoreRaw = GetText(ws, row, colE2Score);
                    var e2LevelRaw = GetText(ws, row, colE2Level);
                    var e2CmtRaw = GetText(ws, row, colE2Cmt);

                    var levelNoteRaw = GetText(ws, row, colLevelNote);

                    if (AllBlank(scoreRaw, levelRaw, m1ScoreRaw, m1LevelRaw, e1ScoreRaw, e1LevelRaw, e1CmtRaw,
                                m2ScoreRaw, m2LevelRaw, e2ScoreRaw, e2LevelRaw, e2CmtRaw, levelNoteRaw))
                    {
                        wouldSkip++;
                        continue;
                    }

                    bool wantsScore = HasAnyScore(scoreRaw, m1ScoreRaw, e1ScoreRaw, m2ScoreRaw, e2ScoreRaw);

                    var subject = ResolveSubjectByName(subjectGroups, subjectName, wantsScore);
                    if (subject == null)
                    {
                        errors.Add(CellErr(ws, row, colSubject, "SubjectName", subjectName, "Không tìm thấy môn trong DB theo tên/alias.", username));
                        continue;
                    }

                    bool isComment = subject.SubjectType == Common.SubjectType.Comment;

                    if (!isComment)
                    {
                        ValidatePair(errors, ws, row, colScore, colLevel, "ScoreNumber", "Level", scoreRaw, levelRaw, username);
                        ValidatePair(errors, ws, row, colM1Score, colM1Level, "MidOneScoreNumber", "MidOneLevel", m1ScoreRaw, m1LevelRaw, username);
                        ValidatePair(errors, ws, row, colE1Score, colE1Level, "EndOneScoreNumber", "EndOneLevel", e1ScoreRaw, e1LevelRaw, username);
                        ValidatePair(errors, ws, row, colM2Score, colM2Level, "MidTwoScoreNumber", "MidTwoLevel", m2ScoreRaw, m2LevelRaw, username);
                        ValidatePair(errors, ws, row, colE2Score, colE2Level, "EndTwoScoreNumber", "EndTwoLevel", e2ScoreRaw, e2LevelRaw, username);
                    }
                    else
                    {
                        if (AllBlank(levelNoteRaw, e1CmtRaw, e2CmtRaw))
                        {
                            errors.Add(CellErr(ws, row, colLevelNote > 0 ? colLevelNote : colE1Cmt, "LevelNote", levelNoteRaw,
                                "Môn dạng nhận xét: cần nhập LevelNote hoặc EndOneComment/EndTwoComment.", username));
                        }
                    }

                    if (errors.Any(e => e.Row == row)) continue;

                    var key = $"{student.Id}|{subject.Id}";
                    if (scoreDict.ContainsKey(key)) wouldUpdate++;
                    else wouldInsert++;
                }

                var ok = errors.Count == 0;
                return BaseResponse.Ok(new
                {
                    Sheet = ws.Name,
                    ClassId = classId,
                    AcademicYear = year,
                    WouldInsert = wouldInsert,
                    WouldUpdate = wouldUpdate,
                    WouldSkip = wouldSkip,
                    ErrorCount = errors.Count,
                    Errors = errors.Take(500)
                }, ok, ok ? "File hợp lệ - có thể Import." : "File có lỗi - xem danh sách Errors theo từng ô.");
            }
            catch (Exception ex)
            {
                return BaseResponse.Ok("Validate thất bại: " + ex.Message, false);
            }
        }

        // =========================================================
        // Helpers (DÙNG CHUNG)
        // =========================================================

        private static string GetText(ExcelWorksheet ws, int r, int c)
            => c <= 0 ? "" : (ws.Cells[r, c].Text ?? "").Trim();

        private static int FindHeaderColAny(ExcelWorksheet ws, int headerRow, params string[] names)
        {
            var lastCol = ws.Dimension?.End.Column ?? 0;
            for (int c = 1; c <= lastCol; c++)
            {
                var t = (ws.Cells[headerRow, c].Text ?? "").Trim();
                if (names.Any(n => string.Equals(t, n, StringComparison.OrdinalIgnoreCase)))
                    return c;
            }
            return 0;
        }

        private static string Normalize(string s)
            => Regex.Replace((s ?? "").Trim().ToLowerInvariant(), @"\s+", " ");

        private static bool AllBlank(params string[] xs)
            => xs.All(x => string.IsNullOrWhiteSpace(x));

        private static bool HasAnyScore(params string[] scoreRaws)
            => scoreRaws.Any(x => !string.IsNullOrWhiteSpace(x));

        private static ExcelCellErrorDto CellErr(ExcelWorksheet ws, int row, int col, string field, string value, string err, string username = null)
            => new()
            {
                Sheet = ws.Name,
                Row = row,
                Col = col,
                Cell = col > 0 ? ws.Cells[row, col].Address : "",
                Field = field,
                Username = username,
                Value = value ?? "",
                Error = err
            };

        private static void ValidatePair(
            List<ExcelCellErrorDto> errors,
            ExcelWorksheet ws,
            int row,
            int scoreCol,
            int levelCol,
            string scoreField,
            string levelField,
            string scoreRaw,
            string levelRaw,
            string username)
        {
            bool hasScore = !string.IsNullOrWhiteSpace(scoreRaw);
            bool hasLevel = !string.IsNullOrWhiteSpace(levelRaw);

            if (!hasScore && !hasLevel) return;

            if (hasScore && !hasLevel)
            {
                errors.Add(CellErr(ws, row, levelCol, levelField, levelRaw, "Thiếu Level (T/H/C) tương ứng với điểm số.", username));
                return;
            }

            if (!hasScore && hasLevel)
            {
                errors.Add(CellErr(ws, row, scoreCol, scoreField, scoreRaw, "Thiếu điểm số tương ứng với Level.", username));
                return;
            }

            if (!TryParseDecimal(scoreRaw, out var d))
            {
                errors.Add(CellErr(ws, row, scoreCol, scoreField, scoreRaw, "Điểm số không hợp lệ (không parse được decimal).", username));
                return;
            }

            if (d < 0 || d > 10)
            {
                errors.Add(CellErr(ws, row, scoreCol, scoreField, scoreRaw, "Điểm phải trong khoảng 0 - 10.", username));
                return;
            }

            if (TryParseLevelCodeNullable(levelRaw) == null)
            {
                errors.Add(CellErr(ws, row, levelCol, levelField, levelRaw, "Level không hợp lệ. Chỉ nhận: T/H/C (hoặc Tốt/Khá/Đạt).", username));
                return;
            }
        }

        private static bool TryParseDecimal(string raw, out decimal d)
        {
            d = 0;
            if (string.IsNullOrWhiteSpace(raw)) return false;
            raw = raw.Replace(",", ".").Trim();

            if (decimal.TryParse(raw, NumberStyles.Any, CultureInfo.InvariantCulture, out d)) return true;
            if (decimal.TryParse(raw, NumberStyles.Any, new CultureInfo("vi-VN"), out d)) return true;
            return false;
        }

        private static decimal? TryParseDecimalNullable(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return null;
            return TryParseDecimal(raw, out var d) ? d : (decimal?)null;
        }

        private static UMLevel? TryParseLevelEnumNullable(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return null;

            raw = raw.Trim().ToLowerInvariant();
            if (raw is "t" or "tốt" or "tot") return UMLevel.T;
            if (raw is "h" or "khá" or "kha") return UMLevel.H;
            if (raw is "c" or "đạt" or "dat") return UMLevel.C;

            if (Enum.TryParse<UMLevel>(raw, true, out var lv)) return lv;
            return null;
        }

        private static string TryParseLevelCodeNullable(string raw)
        {
            var lv = TryParseLevelEnumNullable(raw);
            return lv == null ? null : lv.Value.ToString(); // "T"/"H"/"C"
        }

        private static Subject ResolveSubjectByName(
            Dictionary<string, List<Subject>> groups,
            string subjectName,
            bool wantsScore)
        {
            var alias = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["Ngoại ngữ"] = "Tiếng Anh",
                ["Tiếng việt"] = "Tiếng Việt",
                ["Giáo dục thể chất"] = "GDTC",
                ["TH-CN (Tin học)"] = "Tin học",
                ["TH-CN (Công nghệ)"] = "Công nghệ",
                ["Nghệ thuật( âm nhạc)"] = "Âm nhạc",
                ["Nghệ thuật( mĩ thuật)"] = "Mĩ thuật",
            };

            Subject Pick(List<Subject> list)
            {
                if (list == null || list.Count == 0) return null;
                if (list.Count == 1) return list[0];

                if (wantsScore)
                    return list.FirstOrDefault(x => x.SubjectType != Common.SubjectType.Comment) ?? list[0];

                return list.FirstOrDefault(x => x.SubjectType == Common.SubjectType.Comment) ?? list[0];
            }

            var key = Normalize(subjectName);
            if (groups.TryGetValue(key, out var list1)) return Pick(list1);

            if (alias.TryGetValue(subjectName, out var aliased))
            {
                var k2 = Normalize(aliased);
                if (groups.TryGetValue(k2, out var list2)) return Pick(list2);
            }

            return null;
        }

        // =========================================================
        // EPPlus Safe open (GIỮ NGUYÊN CỦA BẠN)
        // =========================================================
        private static ExcelPackage OpenExcelPackageSafe(MemoryStream original)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            try
            {
                original.Position = 0;
                var p = new ExcelPackage(original);
                _ = p.Workbook.Worksheets.Count;
                return p;
            }
            catch (NullReferenceException ex) when (
                ex.Message.Contains("dataValidation", StringComparison.OrdinalIgnoreCase)
                || ex.Message.Contains("formula1", StringComparison.OrdinalIgnoreCase))
            {
                var fixedMs = FixInvalidDataValidationsInXlsx(original);
                var p2 = new ExcelPackage(fixedMs);
                _ = p2.Workbook.Worksheets.Count;
                return p2;
            }
        }

        private static MemoryStream FixInvalidDataValidationsInXlsx(Stream input)
        {
            var ms = new MemoryStream();
            input.Position = 0;
            input.CopyTo(ms);
            ms.Position = 0;

            using (var zip = new ZipArchive(ms, ZipArchiveMode.Update, leaveOpen: true))
            {
                var sheetEntryNames = zip.Entries
                    .Where(e => e.FullName.StartsWith("xl/worksheets/", StringComparison.OrdinalIgnoreCase)
                             && e.FullName.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))
                    .Select(e => e.FullName)
                    .ToList();

                XNamespace ns = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";

                foreach (var entryName in sheetEntryNames)
                {
                    var entry = zip.GetEntry(entryName);
                    if (entry == null) continue;

                    XDocument doc;
                    using (var s = entry.Open())
                        doc = XDocument.Load(s);

                    var dvs = doc.Descendants(ns + "dataValidation").ToList();
                    int removed = 0;

                    foreach (var dv in dvs)
                    {
                        if (!dv.Elements(ns + "formula1").Any())
                        {
                            dv.Remove();
                            removed++;
                        }
                    }

                    if (removed == 0) continue;

                    var dataValidations = doc.Descendants(ns + "dataValidations").FirstOrDefault();
                    if (dataValidations != null)
                    {
                        var count = dataValidations.Elements(ns + "dataValidation").Count();
                        if (count == 0) dataValidations.Remove();
                        else dataValidations.SetAttributeValue("count", count);
                    }

                    entry.Delete();
                    var newEntry = zip.CreateEntry(entryName);
                    using var ws = newEntry.Open();
                    doc.Save(ws);
                }
            }

            ms.Position = 0;
            return ms;
        }
    }
}
