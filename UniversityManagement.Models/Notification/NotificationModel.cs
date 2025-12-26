using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityManagement.Common;

namespace UniversityManagement.Models.Notification
{
    public class NotificationModel
    {
        public Guid Id { get; set; }
        public string UserId { get; set; }
        public string SenderFullName { get; set; }
        public Guid? GroupId { get; set; }
        public Guid? MessageId { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public bool IsRead { get; set; } = false;
        public NotificationType NotificationType { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
