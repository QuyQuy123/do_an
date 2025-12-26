using AutoMapper;
using DocumentFormat.OpenXml.Office2010.ExcelAc;
using Microsoft.EntityFrameworkCore;
using Serilog;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using UniversityManagement.Common;
using UniversityManagement.Common.Helpers;
using UniversityManagement.Data.Models;
using UniversityManagement.Data.UOW;
using UniversityManagement.Models.DTOs.PagingDto;
using UniversityManagement.Models.LunchNote;
using UniversityManagement.Models.LunchRegistration;
using UniversityManagement.Models.Note;
using UniversityManagement.Models.Notification;
using UniversityManagement.Models.Payment;
using UniversityManagement.Models.Resources;
using static UniversityManagement.Common.Constants;

namespace UniversityManagement.Services.Services
{
    public interface ILunchRegistrationService
    {
        Task<BaseResponseNew<string>> LunchRegistration(string studentId, int preiod);
        Task<PagingResultDto<LunchRegistrationModel>> SearchLunchRegistration(string userId, List<string> roles, int pageIndex, int pageSize);
        Task<BaseResponseNew<List<LunchRegistrationModel>>> GetLunchRegistrationForTakeAttendance(string userId, List<string> roles, string takeAttendanceDateString);
        Task<BaseResponse> TakeAttendance(
     string teacherId,
      LunchNoteRequestModel model
      );
    }
    public class LunchRegistrationService : ILunchRegistrationService
    {

        readonly IMapper _mapper;
        private readonly ILogger _logger = Log.ForContext<LunchRegistrationService>();
        private readonly IUnitOfWork _unitOfWork;

        public LunchRegistrationService(IMapper mapper, IUnitOfWork unitOfWork)
        {
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Filter faqs
        /// </summary>
        /// <param name="keyword">The keyword</param>
        /// <param name="startDate">The start date</param>
        /// <param name="endDate">The end date</param>
        /// <param name="active">Is Active</param>
        /// <returns></returns>
        public async Task<PagingResultDto<LunchRegistrationModel>> SearchLunchRegistration(string userId, List<string> roles, int pageIndex, int pageSize)
        {
            try
            {
                //var classModel = await _unitOfWork.ClassRepository.Get(x => x.Id == classId);
                var lunchRegistrationList = await _unitOfWork.LunchRegistrationRepository.GetAll("Student");
                if (roles.Contains(RoleName.Parent))
                {
                    lunchRegistrationList = lunchRegistrationList.Where(x => x.Student.ParentId == userId);
                }
                if (roles.Contains(RoleName.Teacher))
                {
                    var currentAcademicYear = StringHelper.GetCurrentAcademicYear();
                    var classByTeacher = await _unitOfWork.ClassRepository.Get(x => x.HomeRoomTeacherId == userId);
                    var studentByClass = (await _unitOfWork.StudentClassRepository.FindBy(x => x.ClassId == classByTeacher.Id && x.AcademicYear == currentAcademicYear && !x.IsDeleted)).Select(x => x.StudentId);
                    lunchRegistrationList = lunchRegistrationList.Where(x => studentByClass.Contains(x.StudentId));
                }
                lunchRegistrationList = lunchRegistrationList
                .OrderByDescending(n => n.LastUpdatedDate);

                var lunchRegistrationPagiList = lunchRegistrationList.Skip((pageIndex - 1) * pageSize).Take(pageSize).Select(n => new LunchRegistrationModel
                {
                    Id = n.Id,
                    AcademicYear = n.AcademicYear,
                    StudentId = n.StudentId,
                    Period = n.Period,
                    StudentName = n.Student.FullName,
                    StartDate = n.StartDate,
                    EndDate = n.EndDate,
                }).ToList();

                return new PagingResultDto<LunchRegistrationModel>(lunchRegistrationList.Count(), lunchRegistrationPagiList);
            }
            catch (Exception ex)
            {
                _logger.Error(Messages.FAQGetFail, ex);
                throw new ApplicationException(Messages.FAQGetFail);
            }
        }

        public async Task<BaseResponseNew<List<LunchRegistrationModel>>> GetLunchRegistrationForTakeAttendance(string userId, List<string> roles, string takeAttendanceDateString)
        {
            try
            {
                var takeAttendanceDate = DateTime.MinValue;
                if (!string.IsNullOrEmpty(takeAttendanceDateString))
                {
                    DateTime.TryParseExact(
                       takeAttendanceDateString,
                       "dd/MM/yyyy",
                       CultureInfo.InvariantCulture,
                       DateTimeStyles.None,
                       out takeAttendanceDate
                    );
                }
                var currentAcademicYear = StringHelper.GetCurrentAcademicYear();
                // Lấy lớp chủ nhiệm nếu là giáo viên
                var teacherClass = roles.Contains(RoleName.Teacher)
                    ? await _unitOfWork.ClassRepository.Get(x => x.HomeRoomTeacherId == userId)
                    : null;

                if (roles.Contains(RoleName.Teacher) && teacherClass == null)
                {
                    return BaseResponseNew<List<LunchRegistrationModel>>
                        .FailedMessage("Giáo viên hiện không chủ nhiệm lớp nào");
                }

                // Lấy danh sách học sinh nếu là phụ huynh
                var studentIdsForParent = new List<string>();
                if (roles.Contains(RoleName.Parent))
                {
                    studentIdsForParent = (await _unitOfWork.UserRepository
                        .FindBy(x => x.ParentId == userId))
                        .Select(x => x.Id)
                        .ToList();
                }

                // Build query đăng ký ăn trưa
                var lunchRegistrationQuery = await _unitOfWork.LunchRegistrationRepository.FindBy(
                    x => x.AcademicYear == currentAcademicYear && !x.IsDeleted,
                    "Student"
                );

                // Lọc theo ngày
                if (takeAttendanceDate != DateTime.MinValue)
                {
                    var targetDate = takeAttendanceDate;
                    lunchRegistrationQuery = lunchRegistrationQuery
                        .Where(x => targetDate >= x.StartDate && targetDate <= x.EndDate);
                }

                // Lọc theo role
                if (roles.Contains(RoleName.Parent))
                {
                    lunchRegistrationQuery = lunchRegistrationQuery
                        .Where(x => studentIdsForParent.Contains(x.StudentId));
                }
                else if (roles.Contains(RoleName.Teacher))
                {
                    lunchRegistrationQuery = lunchRegistrationQuery
                        .Where(x => x.ClassId == teacherClass.Id);
                }

                // Load danh sách đăng ký ăn trưa
                var lunchRegistrations = (lunchRegistrationQuery
                    .OrderByDescending(x => x.LastUpdatedDate)
                    .Select(n => new LunchRegistrationModel
                    {
                        Id = n.Id,
                        AcademicYear = n.AcademicYear,
                        StudentId = n.StudentId,
                        StudentName = n.Student.FullName,
                        Period = n.Period,
                        StartDate = n.StartDate,
                        EndDate = n.EndDate,
                    }))
                    .ToList();

                // Lấy all điểm danh
                var registrationIds = lunchRegistrations.Select(x => x.Id).ToList();
                var notesOnTargetDate = await _unitOfWork.LunchNoteRepository.FindBy(
                    x => registrationIds.Contains(x.LunchRegistrationId)
                         && x.NoteDate == takeAttendanceDate
                );

                foreach (var registration in lunchRegistrations)
                {
                    var note = notesOnTargetDate.FirstOrDefault(x => x.LunchRegistrationId == registration.Id);
                    if (note != null)
                    {
                        registration.LunchRegistrationNote = new LunchRegistrationNoteModel
                        {
                            LunchRegistrationId = note.LunchRegistrationId,
                            Note = note.NoteText
                        };
                    }
                }
                return BaseResponseNew<List<LunchRegistrationModel>>.Success(lunchRegistrations);
            }
            catch (Exception ex)
            {
                _logger.Error(Messages.FAQGetFail, ex);
                throw new ApplicationException(Messages.FAQGetFail);
            }
        }
        public async Task<BaseResponseNew<string>> LunchRegistration(string studentId, int preiod)
        {
            var currentAcademicYear = StringHelper.GetCurrentAcademicYear();
            var currentAcademicYearSplit = currentAcademicYear.Split("-");
            var inputStartDate = preiod == 1 ? $"05/09/{currentAcademicYearSplit[0]}" : $"19/01/{currentAcademicYearSplit[1]}";
            var inputEndDate = preiod == 1 ? $"18/01/{currentAcademicYearSplit[1]}" : $"31/05/{currentAcademicYearSplit[1]}";
            var classByStudent = await _unitOfWork.StudentClassRepository.Get(x => x.StudentId == studentId && !x.IsDeleted);
            if (classByStudent == null)
            {
                return BaseResponseNew<string>.FailedMessage("Học sinh đang chưa thuộc lớp nào");
            }
            var lunchRegistrationCheck = await _unitOfWork.LunchRegistrationRepository.Get(x => x.StudentId == studentId && x.Period == preiod && x.AcademicYear == currentAcademicYear && x.IsDeleted == false);
            if (lunchRegistrationCheck != null)
            {
                return BaseResponseNew<string>.FailedMessage("Học sinh đã đăng ký ăn trưa trước đó");
            }
            var classId = (await _unitOfWork.StudentClassRepository.Get(x => x.StudentId == studentId && !x.IsDeleted)).ClassId;
            var className = (await _unitOfWork.ClassRepository.Get(x => x.Id == classId)).Name;
            var studentName = (await _unitOfWork.UserRepository.Get(x => x.Id == studentId)).FullName;
            DateTime.TryParseExact(
                    inputStartDate,
                    "dd/MM/yyyy",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out var startDate
                );
            DateTime.TryParseExact(
                    inputEndDate,
                    "dd/MM/yyyy",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out var endDate
                );
            await _unitOfWork.LunchRegistrationRepository.Add(new LunchRegistration
            {
                StudentId = studentId,
                Period = preiod,
                ClassId = classId,
                AcademicYear = currentAcademicYear,
                StartDate = startDate,
                EndDate = endDate

            });
            //await _unitOfWork.NotificationRepository.Update(noti);
            //await _unitOfWork.SaveChange();
            var qrInfo = $"{studentName} {className} {Common.PaymentType.Lunch.GetDisplayName()}";
            var fee = preiod == 1 ? 1500000 : 1300000;
            var payment = new Payment
            {
                StudentId = studentId,
                PaymentType = Common.PaymentType.Lunch,
                TotalFee = fee,
                PaymentStatus = PaymentStatus.UnPaid,
                AcademicYear = currentAcademicYear,
                ClassName = className,
                QRPayment = $"https://img.vietqr.io/image/MB-0986632690-compact.png" +
                            $"?amount={fee}" +
                            $"&addInfo={Uri.EscapeDataString(qrInfo)}"
            };
            await _unitOfWork.PaymentRepository.Add(payment);
            var noti = new Notification
            {
                UserId = (await _unitOfWork.UserRepository.Get(x => x.Id == studentId)).ParentId,
                Title = $"Đăng ký ăn trưa thành công cho học sinh {studentName} - Lớp {className}",
                NotificationType = NotificationType.LunchRegistration,
                SenderFullName = "Hệ thống",
                IsRead = false
            };
            await _unitOfWork.NotificationRepository.Add(noti);
            return BaseResponseNew<string>.Success("Cập nhật thành công");
        }
        public async Task<BaseResponse> TakeAttendance(
     string teacherId,
      LunchNoteRequestModel model
      )
        {
            try
            {
                var noteDate = DateTime.ParseExact(model.NoteDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                var currentLunchNote = await _unitOfWork.LunchNoteRepository.FindBy(x => x.NoteDate == noteDate && model.LunchRegistrationNoteList.Select(x => x.LunchRegistrationId).ToList().Contains(x.LunchRegistrationId));
                if (currentLunchNote != null && currentLunchNote.Any())
                {
                    await _unitOfWork.LunchNoteRepository.BulkDelete(currentLunchNote.ToList());
                    await _unitOfWork.SaveChange();
                }
                var noteInsert = model.LunchRegistrationNoteList.Select(x => new LunchNote
                {
                    LunchRegistrationId = x.LunchRegistrationId,
                    NoteDate = noteDate,
                    IsPresent = true,
                    NoteText = x.Note
                }).ToList();
                await _unitOfWork.LunchNoteRepository.BulkInsert(noteInsert);
                await _unitOfWork.SaveChange();
                return BaseResponse.Ok("Cập nhật điểm danh thành công", true);
            }
            catch (Exception ex)
            {
                _logger.Error("cập nhật điểm danh lỗi: " + ex.StackTrace);
                return BaseResponse.Ok("Lỗi hệ thống", false);
            }

        }
    }
}
