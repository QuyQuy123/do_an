using System;
using System.ComponentModel.DataAnnotations;
using UniversityManagement.Data.Models.Base;

namespace UniversityManagement.Models
{
    public class IpBlackListModel : BasePersistentTrackedEntity
    {
        [Key]
        public Guid Id { get; set; }
        [Required]
        public string Ip { get; set; }
        [Required]
        public DateTime BlockedUntil { get; set; }
        public int LoginFailedCount { get; set; }
    }
}
