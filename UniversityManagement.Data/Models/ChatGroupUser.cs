using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityManagement.Data.Models.Base;

namespace UniversityManagement.Data.Models
{
    public class ChatGroupUser : BasePersistentTrackedEntity
    {
        public Guid Id { get; set; }
        public Guid GroupId { get; set; }
        public ChatGroup Group { get; set; }

        public string UserId { get; set; }
        public User User { get; set; }
        public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
    }
}
