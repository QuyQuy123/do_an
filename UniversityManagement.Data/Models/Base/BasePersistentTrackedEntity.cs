using System;
using UniversityManagement.Common.Data.Repositories;

namespace UniversityManagement.Data.Models.Base
{
    public class BasePersistentTrackedEntity : BaseTrackedEntity, IPersistentEntity
    {
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
    }
}
