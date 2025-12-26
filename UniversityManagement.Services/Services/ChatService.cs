using AutoMapper;
using Microsoft.AspNetCore.SignalR;
using Renci.SshNet.Common;
using Serilog;
using System;
using System.Linq;
using System.Threading.Tasks;
using UniversityManagement.Data.Models;
using UniversityManagement.Data.UOW;
using UniversityManagement.Models.DTOs.PagingDto;
using UniversityManagement.Models.Notification;
using UniversityManagement.Models.Resources;

namespace UniversityManagement.Services.Services
{
    public interface IChatService
    {
        Task<PagingResultDto<NotificationModel>> SearchNotificationAsync(string userId, int pageIndex, int pageSize);
        Task<BaseResponseNew<object>> GetMyChatGroup(string userId);
        Task<BaseResponseNew<object>> GetDetailGroup(string userId, Guid groupId, int skip = 0,
        int take = 30);
        Task<BaseResponseNew<object>> GetGroupMessages(string userId, Guid groupId, int skip = 0,
        int take = 30);
        Task<BaseResponseNew<object>> EditMessage(string userId, Guid messageId, string newMessage, Guid? AttachmentId);
        Task<BaseResponseNew<object>> DeleteMessage(string userId, Guid messageId);
    }
    public class ChatService : IChatService
    {

        readonly IMapper _mapper;
        private readonly ILogger _logger = Log.ForContext<ChatService>();
        private readonly IUnitOfWork _unitOfWork;
        private readonly IHubContext<ChatHub> _hub;

        public ChatService(IMapper mapper, IUnitOfWork unitOfWork, IHubContext<ChatHub> hub)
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
        public async Task<PagingResultDto<NotificationModel>> SearchNotificationAsync(string userId, int pageIndex, int pageSize)
        {
            try
            {

                //var classModel = await _unitOfWork.ClassRepository.Get(x => x.Id == classId);
                var notiList = (await _unitOfWork.NotificationRepository
                .FindBy(n => n.UserId == userId))
                .OrderByDescending(n => n.CreatedAt)
                .Select(n => new
                {
                    n.Id,
                    n.UserId,
                    n.GroupId,
                    n.MessageId,
                    n.Content,
                    n.Title,
                    n.IsRead,
                    n.CreatedAt
                })
                .ToList();

                var noti = notiList.Skip((pageIndex - 1) * pageSize).Take(pageSize).Select(h => _mapper.Map<NotificationModel>(h)).ToList();

                return new PagingResultDto<NotificationModel>(notiList.Count(), noti);
            }
            catch (Exception ex)
            {
                _logger.Error(Messages.FAQGetFail, ex);
                throw new ApplicationException(Messages.FAQGetFail);
            }
        }
        public async Task<BaseResponseNew<object>> GetMyChatGroup(string userId)
        {
            //Lấy danh sách group của user
            var groupList = (await _unitOfWork.ChatGroupUserRepository
    .FindBy(x => x.UserId == userId && !x.IsDeleted, "User,Group"))
    .ToList();
            // Lấy GroupId list để query 1 lần
            var groupIds = groupList.Select(g => g.GroupId).ToList();
            var chatGroupUserList = (await _unitOfWork.ChatGroupUserRepository.FindBy(x => groupIds.Contains(x.GroupId), "User")).ToList();
            // Lấy last message của toàn bộ group một lượt
            var lastMessages = (await _unitOfWork.MessageRepository
                .FindBy(m => groupIds.Contains(m.GroupId)))
                .GroupBy(m => m.GroupId)
                .Select(g => new
                {
                    GroupId = g.Key,
                    Last = g.OrderByDescending(x => x.CreatedAt).FirstOrDefault()
                })
                .ToList();
            // Map lại dữ liệu
            var groups = groupList.Select(g => new
            {
                g.GroupId,
                g.Group.Name,
                g.Group.CreatedAt,
                
                MemberList = chatGroupUserList.Where(x => x.GroupId == g.GroupId).Select(x => new
                {
                    UserId = x.User.Id,
                    FullName = x.User.FullName,
                    UserName = x.User.UserName,
                    Avatar = x.User.ImageAvatarUrl
                }).ToList(),
                LastMessage = lastMessages != null && lastMessages.Count > 0 ? (lastMessages
                    .FirstOrDefault(l => l.GroupId == g.GroupId)?
                    .Last == null
                    ? null
                    : new
                    {
                        Text = lastMessages.First(l => l.GroupId == g.GroupId).Last.Text,
                        CreatedAt = lastMessages.First(l => l.GroupId == g.GroupId).Last.CreatedAt
                    }) : null
            })
            .OrderByDescending(x => x.LastMessage?.CreatedAt)
            .ToList();
            return BaseResponseNew<object>.Success(groups);
        }

        public async Task<BaseResponseNew<object>> GetDetailGroup(string userId, Guid groupId, int skip = 0,
        int take = 30)
        {
            //Kiểm tra user có thuộc nhóm không
            var inGroup = await _unitOfWork.ChatGroupUserRepository
                .FindBy(x => x.GroupId == groupId && x.UserId == userId && !x.IsDeleted);

            if (inGroup == null)
                return BaseResponseNew<object>.FailedMessage("Bạn không thuộc nhóm này.");

            //Lấy thông tin nhóm
            var group = (await _unitOfWork.ChatGroupRepository
                .FindBy(g => g.Id == groupId))
                .Select(g => new
                {
                    g.Id,
                    g.Name,
                    g.CreatedAt,
                })
                .FirstOrDefault();

            if (group == null)
                return BaseResponseNew<object>.FailedMessage("Không tìm thấy nhóm chat.");

            //Lấy danh sách thành viên
            var membersId = (await _unitOfWork.ChatGroupUserRepository
                .FindBy(cgu => cgu.GroupId == groupId))
                .Select(cgu => cgu.UserId
                )
                .ToList();
            var members = (await _unitOfWork.UserRepository.FindBy(x => membersId.Contains(x.Id))).Select(x => new
            {
                userId = x.Id,
                FullName = x.FullName,
                UserName = x.UserName,
                Avatar = x.ImageAvatarUrl
            });
            //Lấy tin nhắn cũ
            var messages = (await _unitOfWork.MessageRepository
                .FindBy(m => m.GroupId == groupId && !m.IsDeleted, "Sender"))
                .OrderByDescending(m => m.CreatedAt)
                .Skip(skip)
                .Take(take)
                .Select(m => new
                {
                    m.Id,
                    m.Text,
                    m.CreatedAt,
                    m.SenderId,
                    m.Sender.UserName,
                    m.Sender.FullName,
                    m.IsEdited,
                    m.AttachmentId
                })
                .ToList();

            return BaseResponseNew<object>.Success(new
            {
                Group = group,
                Members = members,
                Messages = messages
            });
        }

        public async Task<BaseResponseNew<object>> GetGroupMessages(string userId, Guid groupId, int skip = 0,
        int take = 30)
        {
            // Kiểm tra user có thuộc group hay không
            var inGroup = await _unitOfWork.ChatGroupUserRepository
                .FindBy(x => x.GroupId == groupId && x.UserId == userId);

            if (inGroup == null)
                return BaseResponseNew<object>.FailedMessage("Bạn không thuộc nhóm này");

            var messages = (await _unitOfWork.MessageRepository
                .FindBy(m => m.GroupId == groupId))
                .OrderByDescending(m => m.CreatedAt)
                .Skip(skip)
                .Take(take)
                .Select(m => new
                {
                    m.Id,
                    m.GroupId,
                    m.SenderId,
                    m.Text,
                    m.CreatedAt,
                    Sender = new
                    {
                        m.SenderId,
                        Name = m.Sender.FullName,
                        AvatarUrl = m.Sender.ImageAvatarUrl
                    },
                    Attachment = m.Attachment == null ? null : new
                    {
                        m.Attachment.Id,
                        m.Attachment.FileName,
                        m.Attachment.ContentType,
                        Url = $"/api/attachment/{m.AttachmentId}"
                    }
                })
                .ToList();


            return BaseResponseNew<object>.Success(messages);
        }

        public async Task<BaseResponseNew<object>> EditMessage(string userId, Guid messageId, string newMessage, Guid? AttachmentId)
        {
            var msg = await _unitOfWork.MessageRepository.Get(m => m.Id == messageId);

            if (msg == null)
                return BaseResponseNew<object>.FailedMessage("Message not found");

            //Chỉ người gửi mới được sửa
            if (msg.SenderId != userId)
                return BaseResponseNew<object>.FailedMessage("You cannot edit this message");

            //Không cho sửa nếu đã xoá
            if (msg.IsDeleted)
                return BaseResponseNew<object>.FailedMessage("Message has been deleted");

            msg.Text = newMessage;
            msg.IsEdited = true;
            await _unitOfWork.MessageRepository.Update(msg);
            await _unitOfWork.SaveChange();

            // Báo real-time cho tất cả user trong room
            await _hub.Clients.Group(msg.GroupId.ToString())
                .SendAsync("MessageEdited", new
                {
                    msg.Id,
                    msg.GroupId,
                    msg.Text,
                    msg.AttachmentId,
                    msg.IsEdited
                });
            return BaseResponseNew<object>.SuccessMessage("Chỉnh sửa thành công");
        }

        public async Task<BaseResponseNew<object>> DeleteMessage(string userId, Guid messageId)
        {
            var msg = await _unitOfWork.MessageRepository.Get(m => m.Id == messageId);

            if (msg == null)
                return BaseResponseNew<object>.FailedMessage("Message not found");

            //Chỉ người gửi mới được xoá
            if (msg.SenderId != userId)
                return BaseResponseNew<object>.FailedMessage("You cannot delete this message");

            //Xoá rồi thì không xoá nữa
            if (msg.IsDeleted)
                return BaseResponseNew<object>.FailedMessage("Message already deleted");

            msg.IsDeleted = true;
            msg.DeletedAt = DateTime.UtcNow;

            // Xoá nội dung
            msg.Text = null;
            msg.AttachmentId = null;
            await _unitOfWork.MessageRepository.Delete(msg);
            await _unitOfWork.SaveChange();

            // Broadcast realtime cho mọi user trong group
            await _hub.Clients.Group(msg.GroupId.ToString())
                .SendAsync("MessageDeleted", new
                {
                    msg.Id,
                    msg.GroupId,
                    msg.DeletedAt
                });
            return BaseResponseNew<object>.SuccessMessage("Xóa thành công");
        }
    }
}
