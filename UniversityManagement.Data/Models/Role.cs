using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using UniversityManagement.Common.Data.Repositories;

namespace UniversityManagement.Data.Models
{
    public class Role : IdentityRole, IPersistentEntity, ITrackedEntity
    {
		public virtual ICollection<UserRole> UserRoles { get; set; }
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
    }

}
