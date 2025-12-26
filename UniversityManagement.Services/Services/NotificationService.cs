using AutoMapper;
using Serilog;
using System;
using System.Linq;
using System.Threading.Tasks;
using UniversityManagement.Data.UOW;
using UniversityManagement.Models.DTOs.PagingDto;
using UniversityManagement.Models.Notification;
using UniversityManagement.Models.Resources;

namespace UniversityManagement.Services.Services
{
    public interface INotificationService
    {
        Task<PagingResultDto<NotificationModel>> SearchNotificationAsync(string userId, int pageIndex, int pageSize);
        Task<BaseResponseNew<string>> UpdateReadNotifications(Guid notiId);
        Task<BaseResponseNew<string>> UpdateReadNotificationsByGroup(Guid groupId);
    }
    public class NotificationService : INotificationService
    {

        readonly IMapper _mapper;
        private readonly ILogger _logger = Log.ForContext<NotificationService>();
        private readonly IUnitOfWork _unitOfWork;

        public NotificationService(IMapper mapper, IUnitOfWork unitOfWork)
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
        public async Task<PagingResultDto<NotificationModel>> SearchNotificationAsync(string userId, int pageIndex, int pageSize)
        {
            try
            {
                //var classModel = await _unitOfWork.ClassRepository.Get(x => x.Id == classId);
                var notiList = (await _unitOfWork.NotificationRepository
                .FindBy(n => n.UserId == userId, "Message.Sender"))
                .OrderByDescending(n => n.CreatedAt)
                .Select(n => new NotificationModel
                {
                    Id = n.Id,
                    UserId = n.UserId,
                    GroupId = n.GroupId,
                    MessageId = n.MessageId,
                    Content = n.Content,
                    Title = n.Title,
                    IsRead = n.IsRead,
                    CreatedAt = n.CreatedAt,
                    SenderFullName = n.Message.Sender.FullName ?? n.SenderFullName,
                    NotificationType = n.NotificationType
                })
                .ToList();

                var noti = notiList.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();

                return new PagingResultDto<NotificationModel>(notiList.Count(), noti);
            }
            catch (Exception ex)
            {
                _logger.Error(Messages.FAQGetFail, ex);
                throw new ApplicationException(Messages.FAQGetFail);
            }
        }

        public async Task<BaseResponseNew<string>> UpdateReadNotifications(Guid notiId)
        {
            var noti = await _unitOfWork.NotificationRepository.Get(x => x.Id == notiId);
            noti.IsRead = true;
            await _unitOfWork.NotificationRepository.Update(noti);
            await _unitOfWork.SaveChange();
            return BaseResponseNew<string>.Success("Cập nhật thành công");
        }
        public async Task<BaseResponseNew<string>> UpdateReadNotificationsByGroup(Guid groupId)
        {
            var noti = (await _unitOfWork.NotificationRepository.FindBy(x => x.GroupId == groupId)).ToList();
            foreach (var item in noti)
            {
                item.IsRead = true;
            }
            await _unitOfWork.NotificationRepository.BulkUpdate(noti);
            await _unitOfWork.SaveChange();
            return BaseResponseNew<string>.Success("Cập nhật thành công");
        }
    }
}
