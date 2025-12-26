using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityManagement.Common.Helpers;

using UniversityManagement.Common;

using UniversityManagement.Data.Models.Base;
using UniversityManagement.Common;

namespace UniversityManagement.Data.Models
{
    public class Notification : BasePersistentTrackedEntity
    {
        public Guid Id { get; set; }
        public string UserId { get; set; }        // Ai nhận thông báo
        public Guid? GroupId { get; set; }        // Nhóm nào (nếu có)
        public Guid? MessageId { get; set; }      // Gắn với tin nhắn nào
        public string Title { get; set; }
        public string Content { get; set; }
        public string SenderFullName { get; set; }
        public bool IsRead { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        [Required]
        [NotMapped]
        public NotificationType NotificationType { get; set; }
        [Column("NotificationType")]
        public string NotificationTypeString
        {
            get { return NotificationType.ToString(); }
            private set { NotificationType = value.ParseEnum<NotificationType>(); }
        }



        public Message Message { get; set; }
        public ChatGroup Group { get; set; }
    }
}
