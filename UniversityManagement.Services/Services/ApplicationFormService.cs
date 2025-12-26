using AutoMapper;
using Microsoft.AspNetCore.SignalR;
using Renci.SshNet.Common;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UniversityManagement.Common;
using UniversityManagement.Data.Models;
using UniversityManagement.Data.UOW;
using UniversityManagement.Models.ApplicationForm;
using UniversityManagement.Models.DTOs.PagingDto;
using UniversityManagement.Models.Feedback;
using UniversityManagement.Models.Notification;
using UniversityManagement.Models.Resources;
using static UniversityManagement.Common.Constants;

namespace UniversityManagement.Services.Services
{
    public interface IApplicationFormService
    {
        Task<PagingResultDto<object>> SearchApplicationForms(string searchString, ApplicationFormType applicationFormType, string userId, List<string> roles, int pageIndex, int pageSize);
        //Task<BaseResponseNew<object>> GetMyChatGroup(string userId);
        //Task<BaseResponseNew<object>> GetDetailGroup(string userId, Guid groupId, int skip = 0,
        //int take = 30);
        //Task<BaseResponseNew<object>> GetGroupMessages(string userId, Guid groupId, int skip = 0,
        //int take = 30);
        Task<BaseResponseNew<object>> CreateApplicationForm(string userId, ApplicationFormModel model);

        Task<BaseResponseNew<object>> EditApplicationForm(string userId, List<string> roles, ApplicationFormModel model);
        //Task<BaseResponseNew<object>> DeleteMessage(string userId, Guid messageId);
    }
    public class ApplicationFormService : IApplicationFormService
    {

        readonly IMapper _mapper;
        private readonly ILogger _logger = Log.ForContext<FeedbackService>();
        private readonly IUnitOfWork _unitOfWork;
        private readonly IHubContext<ChatHub> _hub;

        public ApplicationFormService(IMapper mapper, IUnitOfWork unitOfWork, IHubContext<ChatHub> hub)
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
        public async Task<PagingResultDto<object>> SearchApplicationForms(string searchString, ApplicationFormType applicationFormType, string userId, List<string> roles, int pageIndex, int pageSize)
        {
            try
            {

                //var classModel = await _unitOfWork.ClassRepository.Get(x => x.Id == classId);
                var responseList = (await _unitOfWork.ApplicationFormRepository
                .FindBy(f => roles.Contains(RoleName.Admin) || f.UserId == userId, "User"))
                .OrderByDescending(n => n.LastUpdatedDate)
                .Select(n => new
                {
                    n.Id,
                    n.UserId,
                    n.User.Email,
                    n.User.FullName,
                    n.Reason,
                    n.Reply,
                    n.ApplicationFormString,
                    n.ApplicationFormTypeString,
                    n.LastUpdatedBy,
                    n.FileUrl
                })
                .ToList();

                var response = responseList.Skip((pageIndex - 1) * pageSize).Take(pageSize).Select(x => (object)x).ToList();

                return new PagingResultDto<object>(responseList.Count(), response);
            }
            catch (Exception ex)
            {
                _logger.Error(Messages.FAQGetFail, ex);
                throw new ApplicationException(Messages.FAQGetFail);
            }
        }

        public async Task<BaseResponseNew<object>> CreateApplicationForm(string userId, ApplicationFormModel model)
        {
            model.ApplicationFormStatus = ApplicationFormStatus.Progress;
            model.UserId = userId;
            await _unitOfWork.ApplicationFormRepository.Add(_mapper.Map<ApplicationForm>(model));

            return BaseResponseNew<object>.SuccessMessage("Thêm mới thành công");
        }
        public async Task<BaseResponseNew<object>> EditApplicationForm(string userId, List<string> roles, ApplicationFormModel model)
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

        //    public async Task<BaseResponseNew<object>> DeleteMessage(string userId, Guid messageId)
        //    {
        //        var msg = await _unitOfWork.MessageRepository.Get(m => m.Id == messageId);

        //        if (msg == null)
        //            return BaseResponseNew<object>.FailedMessage("Message not found");

        //        //Chỉ người gửi mới được xoá
        //        if (msg.SenderId != userId)
        //            return BaseResponseNew<object>.FailedMessage("You cannot delete this message");

        //        //Xoá rồi thì không xoá nữa
        //        if (msg.IsDeleted)
        //            return BaseResponseNew<object>.FailedMessage("Message already deleted");

        //        msg.IsDeleted = true;
        //        msg.DeletedAt = DateTime.UtcNow;

        //        // Xoá nội dung
        //        msg.Text = null;
        //        msg.AttachmentId = null;
        //        await _unitOfWork.MessageRepository.Delete(msg);
        //        await _unitOfWork.SaveChange();

        //        // Broadcast realtime cho mọi user trong group
        //        await _hub.Clients.Group(msg.GroupId.ToString())
        //            .SendAsync("MessageDeleted", new
        //            {
        //                msg.Id,
        //                msg.GroupId,
        //                msg.DeletedAt
        //            });
        //        return BaseResponseNew<object>.SuccessMessage("Xóa thành công");
        //    }
    }
}
