using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using UniversityManagement.Common;
using UniversityManagement.Common.Helpers;
using UniversityManagement.Data.Models;
using UniversityManagement.Data.UOW;
using UniversityManagement.Infrastructure.Services.Logging;
using UniversityManagement.Models.Notification;

public class ChatHub : Hub
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly LoggerService<ChatHub> _logger;
    public ChatHub(IUnitOfWork unitOfWork) { _unitOfWork = unitOfWork; _logger = new LoggerService<ChatHub>(); }

    // Sự kiện khi user kết nối tới SignalR
    public override async Task OnConnectedAsync()
    {
        var userId = Context.UserIdentifier; // lấy từ JWT

        if (!string.IsNullOrEmpty(userId))
        {
            // Add user vào group cá nhân
            await Groups.AddToGroupAsync(Context.ConnectionId, $"USER_{userId}");
            _logger.Information($"User {userId} joined group USER_{userId}");
        }
        else
        {
            _logger.Information("Kết nối không có UserIdentifier, có thể chưa đăng nhập.");
        }

        await base.OnConnectedAsync();
    }

    // Sự kiện khi user disconnect
    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var userId = Context.UserIdentifier;

        if (!string.IsNullOrEmpty(userId))
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"USER_{userId}");
            _logger.Information($"User {userId} left group USER_{userId}");
        }

        await base.OnDisconnectedAsync(exception);
    }
    // Called when client wants to join a group chat
    public async Task JoinGroup(Guid groupId)
    {
        _logger.Information("JoinGroup : " + groupId);
        await Groups.AddToGroupAsync(Context.ConnectionId, groupId.ToString());
        // optional: notify group members
        await Clients.Group(groupId.ToString()).SendAsync("UserJoined", Context.UserIdentifier, groupId);
    }

    public async Task LeaveGroup(Guid groupId)
    {
        _logger.Information("LeaveGroup : " + groupId);
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupId.ToString());
        await Clients.Group(groupId.ToString()).SendAsync("UserLeft", Context.UserIdentifier, groupId);
    }

    // Client calls SendMessage after optionally uploading a file and getting attachmentId
    public async Task SendMessage(Guid groupId, string text, Guid? attachmentId)
    {
        try
        {
            var senderId = Context.UserIdentifier ?? Context.ConnectionId ?? Guid.NewGuid().ToString(); // use authenticated id in prod
            _logger.Information("SendMessage : " + groupId + "-" + senderId);

            var msg = new Message
            {
                GroupId = groupId,
                SenderId = senderId,
                Text = text,
                AttachmentId = attachmentId,
                CreatedAt = DateTime.UtcNow
            };

            var message = await _unitOfWork.MessageRepository.Add(msg);

            // Lấy danh sách user trong group
            var members = (await _unitOfWork.ChatGroupUserRepository
                .FindBy(x => x.GroupId == groupId))
                .Select(x => x.UserId)
                .ToList();

            //Push realtime message đến user đang mở màn hình chat
            await Clients.Group(groupId.ToString())
                .SendAsync("ReceiveMessage", new
                {
                    msg.Id,
                    msg.Text,
                    msg.SenderId,
                    msg.CreatedAt,
                    msg.AttachmentId,
                    msg.GroupId
                });

            ////Gửi thông báo tới user KHÔNG mở group chat
            var userSend = await _unitOfWork.UserRepository.Get(x => x.Id == senderId);
            foreach (var memberId in members)
            {
                if (memberId == senderId)
                    continue; // Không gửi cho chính người gửi
                var noti = new Notification
                {
                    UserId = memberId,
                    GroupId = groupId,
                    MessageId = message.Id,
                    Title = "Tin nhắn mới",
                    Content = msg.Text,
                    IsRead = false,
                    NotificationType = NotificationType.Message
                };
                await _unitOfWork.NotificationRepository.Add(noti);
                //Gửi noti realtime cá nhân
                await Clients.Group($"USER_{memberId}")
                    .SendAsync("ReceiveNotification", new NotificationModel
                    {
                        UserId = memberId,
                        GroupId = groupId,
                        MessageId = message.Id,
                        Title = "Tin nhắn mới",
                        Content = msg.Text,
                        IsRead = false,
                        SenderFullName = userSend != null ? userSend.FullName : ""
                    });
            }

            // Prepare DTO to send to clients
            //var dto = new
            //{
            //    Id = msg.Id,
            //    GroupId = msg.GroupId,
            //    SenderId = msg.SenderId,
            //    Text = msg.Text,
            //    AttachmentId = msg.AttachmentId,
            //    CreatedAt = msg.CreatedAt
            //};

            //await Clients.Group(groupId.ToString()).SendAsync("ReceiveMessage", dto);
        }
        catch (Exception ex)
        {
            _logger.Error("SendMessage err: " + ex.ObjectToJson());
            throw;
        }

    }

    // Optional: fetch last N messages for a group
    public async Task GetRecentMessages(Guid groupId, int take = 50)
    {
        var messages = (await _unitOfWork.MessageRepository
            .FindBy(m => m.GroupId == groupId))
            .OrderByDescending(m => m.CreatedAt)
            .Take(take)
            .Select(m => new
            {
                m.Id,
                m.GroupId,
                m.SenderId,
                m.Text,
                m.AttachmentId,
                m.CreatedAt
            }).ToList();

        await Clients.Caller.SendAsync("RecentMessages", messages);
    }
}