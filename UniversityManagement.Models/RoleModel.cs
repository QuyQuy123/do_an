using Microsoft.AspNetCore.Identity;
using System;
using System.ComponentModel.DataAnnotations;

namespace UniversityManagement.Models
{
    public class RoleModel : IdentityRole
    {
        public string RoleId { get; set; }
        [Required, MaxLength(250)]
        public override string Name { get; set; }
        [Required, MaxLength(2500)]
        public string Description { get; set; }
        public bool Active { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
        public DateTime LastUpdatedDate { get; set; }
        public string LastUpdatedBy { get; set; }
        public string LastUpdatedByName { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public string CreatedByName { get; set; }
        public int UserCount { get; set; }

    }
}
