using System;
using UniversityManagement.Data.Models.Base;

namespace UniversityManagement.Data.Models
{
    public class Message : BasePersistentTrackedEntity
    {
        public Guid Id { get; set; }
        public Guid GroupId { get; set; }
        public ChatGroup Group { get; set; }
        public string SenderId { get; set; }
        public string Text { get; set; }
        public bool IsEdited { get; set; }
        public Guid? AttachmentId { get; set; }
        public Attachment Attachment { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public User Sender { get; set; }
    }
}
