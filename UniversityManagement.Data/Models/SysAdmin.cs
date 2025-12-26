using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using UniversityManagement.Common;
using UniversityManagement.Data.Models.Base;

namespace UniversityManagement.Data.Models
{
    public class SysAdmin : BasePersistentTrackedEntity
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public string UserId { get; set; }

        [Required]
        public bool Active { get; set; }

        [Required]
        public SysAdminType Type { get; set; }

        public Guid? ProductProviderId { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; }
    }
}
