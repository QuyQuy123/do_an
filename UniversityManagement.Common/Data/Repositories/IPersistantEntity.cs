using System;

namespace UniversityManagement.Common.Data.Repositories
{
    public interface IPersistentEntity
    {
        bool IsDeleted { get; set; }
        DateTime? DeletedAt { get; set; }
    }
}
