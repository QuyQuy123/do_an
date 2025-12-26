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
using UniversityManagement.Models.DTOs.PagingDto;
using UniversityManagement.Models.Feedback;
using UniversityManagement.Models.Notification;
using UniversityManagement.Models.Resources;
using static UniversityManagement.Common.Constants;

namespace UniversityManagement.Services.Services
{
    public interface IFeedbackService
    {
        Task<PagingResultDto<object>> SearchFeedbacks(string searchString, FeedbackType feedbackType, string userId, List<string> roles, int pageIndex, int pageSize);
        //Task<BaseResponseNew<object>> GetMyChatGroup(string userId);
        //Task<BaseResponseNew<object>> GetDetailGroup(string userId, Guid groupId, int skip = 0,
        //int take = 30);
        //Task<BaseResponseNew<object>> GetGroupMessages(string userId, Guid groupId, int skip = 0,
        //int take = 30);
        Task<BaseResponseNew<object>> CreateFeedback(string userId, FeedbackModel model);

        Task<BaseResponseNew<object>> EditFeedback(string userId, List<string> roles, FeedbackModel model);
        //Task<BaseResponseNew<object>> DeleteMessage(string userId, Guid messageId);
    }
    public class FeedbackService : IFeedbackService
    {

        readonly IMapper _mapper;
        private readonly ILogger _logger = Log.ForContext<FeedbackService>();
        private readonly IUnitOfWork _unitOfWork;
        private readonly IHubContext<ChatHub> _hub;

        public FeedbackService(IMapper mapper, IUnitOfWork unitOfWork, IHubContext<ChatHub> hub)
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
        public async Task<PagingResultDto<object>> SearchFeedbacks(string searchString, FeedbackType feedbackType, string userId, List<string> roles, int pageIndex, int pageSize)
        {
            try
            {

                //var classModel = await _unitOfWork.ClassRepository.Get(x => x.Id == classId);
                var responseList = (await _unitOfWork.FeedbackRepository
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
                    n.FeedbackStatusString,
                    n.FeedbackTypeString,
                    n.LastUpdatedBy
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

        public async Task<BaseResponseNew<object>> CreateFeedback(string userId, FeedbackModel model)
        {
            model.FeedbackStatus = FeedbackStatus.Progress;
            model.UserId = userId;
            await _unitOfWork.FeedbackRepository.Add(_mapper.Map<Feedback>(model));

            return BaseResponseNew<object>.SuccessMessage("Thêm mới thành công");
        }
        public async Task<BaseResponseNew<object>> EditFeedback(string userId, List<string> roles, FeedbackModel model)
        {
            var feedback = await _unitOfWork.FeedbackRepository.Get(m => m.Id == model.Id);

            if ((roles.Contains(RoleName.Parent) && userId != feedback.UserId) || feedback == null)
                return BaseResponseNew<object>.FailedMessage("Không tìm thấy feedback");
            if (feedback.FeedbackStatus == FeedbackStatus.Approved || feedback.FeedbackStatus == FeedbackStatus.Reject)
            {
                return BaseResponseNew<object>.FailedMessage("Không được chỉnh sửa");
            }
            if (roles.Contains(RoleName.Parent))
            {
                feedback.Reason = model.Reason;
                feedback.FeedbackType = model.FeedbackType;
                feedback.FeedbackStatus = FeedbackStatus.Progress;
            }

            if (roles.Contains(RoleName.Admin) || roles.Contains(RoleName.Teacher))
            {
                feedback.FeedbackStatus = model.FeedbackStatus;
                feedback.Reply = model.Reply;
            }
            await _unitOfWork.FeedbackRepository.Update(feedback);
            await _unitOfWork.SaveChange();

            if (roles.Contains(RoleName.Admin) || roles.Contains(RoleName.Teacher))
            {
                var user = await _unitOfWork.UserRepository.Get(x => x.Id == userId);
                var noti = new Notification
                {
                    UserId = feedback.UserId,
                    Title = $"Có phản hồi từ {user.FullName} về feedback của bạn",
                    NotificationType = NotificationType.Feedback,
                    SenderFullName = user.FullName,
                    IsRead = false
                };
                await _unitOfWork.NotificationRepository.Add(noti);
                await _hub.Clients.Group($"USER_{feedback.UserId}")
                   .SendAsync("ReceiveNotification", new Notification
                   {
                       UserId = feedback.UserId,
                       Title = $"Có phản hồi từ {user.FullName} về feedback của bạn",
                       NotificationType = NotificationType.Feedback,
                       SenderFullName = user.FullName,
                       IsRead = false
                   });
            }

            return BaseResponseNew<object>.SuccessMessage("Chỉnh sửa thành công");
        }
    }
}
