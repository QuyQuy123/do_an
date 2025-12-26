using AutoMapper;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.SignalR;
using Renci.SshNet.Common;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Threading;
using System.Threading.Tasks;
using Telegram.Bot.Types;
using UniversityManagement.Common;
using UniversityManagement.Common.Helpers;
using UniversityManagement.Data.Models;
using UniversityManagement.Data.UOW;
using UniversityManagement.Models.ApplicationForm;
using UniversityManagement.Models.DTOs.PagingDto;
using UniversityManagement.Models.Feedback;
using UniversityManagement.Models.Notification;
using UniversityManagement.Models.Payment;
using UniversityManagement.Models.Resources;
using static UniversityManagement.Common.Constants;

namespace UniversityManagement.Services.Services
{
    public interface IPaymentService
    {
        Task<PagingResultDto<object>> SearchPaymentList(string searchString, PaymentType? paymentType, PaymentStatus? paymentStatus, int? gradeId, int? classId, int pageIndex, int pageSize);

        Task<BaseResponseNew<object>> AddPayment(AddPaymentRequestBody model);
        Task<BaseResponseNew<object>> ConfirmPaid(int IdPayment);
        Task<BaseResponseNew<object>> EditPayment(string userId, List<string> roles, ApplicationFormModel model);
        //Task<BaseResponseNew<object>> DeleteMessage(string userId, Guid messageId);
    }
    public class PaymentService : IPaymentService
    {

        readonly IMapper _mapper;
        private readonly ILogger _logger = Log.ForContext<FeedbackService>();
        private readonly IUnitOfWork _unitOfWork;
        private readonly IHubContext<ChatHub> _hub;

        public PaymentService(IMapper mapper, IUnitOfWork unitOfWork, IHubContext<ChatHub> hub)
        {
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _hub = hub;
        }

        /// <summary>
        /// Filter faqs
        /// </summary>
        /// <param name="keyword">The keyword</param>
        /// <param name="startDate">The start date</param>
        /// <param name="endDate">The end date</param>
        /// <param name="active">Is Active</param>
        /// <returns></returns>
        public async Task<PagingResultDto<object>> SearchPaymentList(string searchString, PaymentType? paymentType, PaymentStatus? paymentStatus, int? gradeId, int? classId, int pageIndex, int pageSize)
        {
            try
            {

                //var classModel = await _unitOfWork.ClassRepository.Get(x => x.Id == classId);
                var paymentListQuery = await _unitOfWork.PaymentRepository.GetAll("Student,Student.StudentClasses,Student.StudentClasses.Class");
                
                if (!string.IsNullOrEmpty(searchString))
                {
                    paymentListQuery = paymentListQuery.Where(x => x.Student.FullName.ToLower().Contains(searchString.ToLower()));
                }
                
                if (paymentType != null)
                {
                    paymentListQuery = paymentListQuery.Where(x => x.PaymentTypeString == paymentType.ToString());
                }
                
                if (paymentStatus != null)
                {
                    paymentListQuery = paymentListQuery.Where(x => x.PaymentStatusString == paymentStatus.ToString());
                }
                
                // Filter by gradeId
                if (gradeId != null && gradeId > 0)
                {
                    paymentListQuery = paymentListQuery.Where(x => 
                        x.Student.StudentClasses.Any(sc => !sc.IsDeleted && sc.Class.GradeId == gradeId));
                }
                
                // Filter by classId
                if (classId != null && classId > 0)
                {
                    paymentListQuery = paymentListQuery.Where(x => 
                        x.Student.StudentClasses.Any(sc => !sc.IsDeleted && sc.ClassId == classId));
                }
                
                var paymentList = paymentListQuery.OrderByDescending(n => n.LastUpdatedDate)
                .Select(n => new
                {
                    n.Id,
                    n.Student.FullName,
                    n.Student.DOB,
                    n.ClassName,
                    n.TotalFee,
                    n.PaymentTypeString,
                    n.PaymentStatusString,
                    n.QRPayment
                })
                .ToList();

                var response = paymentList.Skip((pageIndex - 1) * pageSize).Take(pageSize).Select(x => (object)x).ToList();

                return new PagingResultDto<object>(paymentList.Count(), response);
            }
            catch (Exception ex)
            {
                _logger.Error(Messages.FAQGetFail, ex);
                throw new ApplicationException(Messages.FAQGetFail);
            }
        }

        public async Task<BaseResponseNew<object>> AddPayment(AddPaymentRequestBody model)
        {
            
            // 1. VALIDATE ĐẦU VÀO
   
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            if (model.TotalFee <= 0)
                throw new Exception("Tổng tiền phải lớn hơn 0.");

            var currentAcademicYear = StringHelper.GetCurrentAcademicYear();

            // 2. LẤY DANH SÁCH CLASS THEO KHỐI
            var classIdByGrade = (await _unitOfWork.ClassRepository
                .FindBy(x => x.GradeId == model.GradeId))
                .Select(x => x.Id)
                .ToList();

            if (!classIdByGrade.Any())
                return BaseResponseNew<object>.FailedMessage("Không có lớp nào trong khối này"); // Không có lớp -> không cần xử lý tiếp

            // 3. LẤY DANH SÁCH HỌC SINH THEO CLASS
            var studentByClass = (await _unitOfWork.StudentClassRepository
                .FindBy(x => classIdByGrade.Contains(x.ClassId), "Student,Class"))
                .Where(x => !x.IsDeleted)
                .ToList();

            if (!studentByClass.Any())
                return BaseResponseNew<object>.FailedMessage("Không có học sinh trong khối này"); // Không có học sinh

            // 4. LẤY DANH SÁCH STUDENT ID
            var studentIdByClass = studentByClass
                .Select(x => x.StudentId)
                .Distinct()
                .ToList();

            var parentIdbyStudent = (await _unitOfWork.UserRepository
                .FindBy(x => studentIdByClass.Contains(x.Id)))
                .Select(x => x.ParentId)
                .Distinct()
                .ToList();
            // 5. LẤY DANH SÁCH HỌC SINH ĐÃ ĐĂNG KÝ ĂN

            HashSet<string> lunchRegisterStudentIdSet = new();

            if (model.PaymentType == PaymentType.Lunch)
            {
                lunchRegisterStudentIdSet = (await _unitOfWork.LunchRegistrationRepository
                    .FindBy(x =>
                        x.AcademicYear == currentAcademicYear &&
                        studentIdByClass.Contains(x.StudentId)))
                    .Select(x => x.StudentId)
                    .ToHashSet(); // Dùng HashSet để Contains nhanh O(1)
            }

            // 6. TẠO DANH SÁCH PAYMENT
            var paymentList = new List<Payment>();

            foreach (var student in studentByClass)
            {
                // Nếu là tiền ăn nhưng học sinh chưa đăng ký → bỏ qua
                if (model.PaymentType == PaymentType.Lunch &&
                    !lunchRegisterStudentIdSet.Contains(student.StudentId))
                    continue;

                var qrInfo = $"{student.Student.FullName} {student.Class.Name} {model.PaymentType.GetDisplayName()}";

                paymentList.Add(new Payment
                {
                    StudentId = student.StudentId,
                    PaymentType = model.PaymentType,
                    TotalFee = model.TotalFee,
                    PaymentStatus = PaymentStatus.UnPaid,
                    AcademicYear = currentAcademicYear,
                    ClassName = student.Class?.Name,

                    // Encode URL để tránh lỗi tiếng Việt và dấu cách
                    QRPayment = $"https://img.vietqr.io/image/MB-0986632690-compact.png" +
                                $"?amount={model.TotalFee}" +
                                $"&addInfo={Uri.EscapeDataString(qrInfo)}"
                });
            }

            // 7. BULK INSERT (CHỈ KHI CÓ DỮ LIỆU)
            if (paymentList.Any())
                //UserId = applicationForm.UserId,
                //    Title = $"Có phản hồi từ {user.FullName} về đơn của bạn",
                //    NotificationType = NotificationType.ApplicationForm,
                //    SenderFullName = user.FullName,
                //    IsRead = false
            {
                // Create a lookup dictionary for fast student lookup
                var studentLookup = studentByClass.ToDictionary(x => x.StudentId, x => x.Student);
                
                foreach (var payment in paymentList)
                {
                    // Get student from lookup instead of payment.Student (which is null)
                    if (studentLookup.TryGetValue(payment.StudentId, out var student))
                    {
                        var noti = new Notification
                        {
                            UserId = parentIdbyStudent.FirstOrDefault(x => x == student.ParentId),
                            Title = $"Học sinh {student.FullName} có khoản phí mới cần thanh toán",
                            NotificationType = NotificationType.Payment,
                            SenderFullName = "Hệ thống",
                            IsRead = false
                        };
                        await _unitOfWork.NotificationRepository.Add(noti);
                    }
                }
                await _unitOfWork.PaymentRepository.BulkInsert(paymentList);
            }

            return BaseResponseNew<object>.SuccessMessage("Thêm mới thành công");
        }
        public async Task<BaseResponseNew<object>> EditPayment(string userId, List<string> roles, ApplicationFormModel model)
        {
            var applicationForm = await _unitOfWork.ApplicationFormRepository.Get(m => m.Id == model.Id);

            if ((roles.Contains(RoleName.Parent) && userId != applicationForm.UserId) || applicationForm == null)
                return BaseResponseNew<object>.FailedMessage("Không tìm thấy feedback");
            if (applicationForm.ApplicationFormStatus == ApplicationFormStatus.Approved || applicationForm.ApplicationFormStatus == ApplicationFormStatus.Reject)
            {
                return BaseResponseNew<object>.FailedMessage("Không được chỉnh sửa");
            }
            if (roles.Contains(RoleName.Parent))
            {
                applicationForm.Reason = model.Reason;
                applicationForm.ApplicationFormType = model.ApplicationFormType;
                applicationForm.ApplicationFormStatus = ApplicationFormStatus.Progress;
            }

            if (roles.Contains(RoleName.Admin) || roles.Contains(RoleName.Teacher))
            {
                applicationForm.ApplicationFormStatus = model.ApplicationFormStatus;
                applicationForm.Reply = model.Reply;
            }
            await _unitOfWork.ApplicationFormRepository.Update(applicationForm);
            await _unitOfWork.SaveChange();

            if (roles.Contains(RoleName.Admin) || roles.Contains(RoleName.Teacher))
            {
                var user = await _unitOfWork.UserRepository.Get(x => x.Id == userId);
                var noti = new Notification
                {
                    UserId = applicationForm.UserId,
                    Title = $"Có phản hồi từ {user.FullName} về đơn của bạn",
                    NotificationType = NotificationType.ApplicationForm,
                    SenderFullName = user.FullName,
                    IsRead = false
                };
                await _unitOfWork.NotificationRepository.Add(noti);
                await _hub.Clients.Group($"USER_{applicationForm.UserId}")
                   .SendAsync("ReceiveNotification", new Notification
                   {
                       UserId = applicationForm.UserId,
                       Title = $"Có phản hồi từ {user.FullName} về đơn của bạn",
                       NotificationType = NotificationType.ApplicationForm,
                       SenderFullName = user.FullName,
                       IsRead = false
                   });
            }

            return BaseResponseNew<object>.SuccessMessage("Chỉnh sửa thành công");
        }
        public async Task<BaseResponseNew<object>> ConfirmPaid(int IdPayment)
        {
            try
            {
                // 1. LẤY THÔNG TIN PAYMENT THEO ID
                var payment = await _unitOfWork.PaymentRepository.Get(x => x.Id == IdPayment);

                // Không tìm thấy bản ghi
                if (payment == null)
                    return BaseResponseNew<object>.FailedMessage("Không tìm thấy thông tin thanh toán.");

                // 2. KIỂM TRA TRẠNG THÁI HIỆN TẠI
                if (payment.PaymentStatus == PaymentStatus.Paid)
                    return BaseResponseNew<object>.FailedMessage("Khoản thanh toán này đã được thanh toán trước đó.");

                // 3. CẬP NHẬT TRẠNG THÁI
                payment.PaymentStatus = PaymentStatus.Paid;
                var student = await _unitOfWork.UserRepository.Get(x => x.Id == payment.StudentId);
                var parent = await _unitOfWork.UserRepository.Get(x => x.Id == student.ParentId);
                var noti = new Notification
                {
                    UserId = parent.Id,
                    Title = $"Học sinh {student.FullName} đã thanh toán thành công khoản phí {payment.PaymentType.GetDisplayName()}",
                    NotificationType = NotificationType.Payment,
                    SenderFullName = "Hệ thống",
                    IsRead = false
                };
                await _unitOfWork.NotificationRepository.Add(noti);
                // 4. CẬP NHẬT DATABASE
                await _unitOfWork.PaymentRepository.Update(payment);
                await _unitOfWork.SaveChange();

                // 5. TRẢ KẾT QUẢ THÀNH CÔNG
                return BaseResponseNew<object>.SuccessMessage("Chỉnh sửa thành công");
            }
            catch (Exception ex)
            {
                return BaseResponseNew<object>.FailedMessage("Có lỗi xảy ra khi cập nhật trạng thái thanh toán.");
            }
        }
    }
}
