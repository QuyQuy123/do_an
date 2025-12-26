using System;

namespace UniversityManagement.Common.Data.Repositories
{
    public interface ITrackedEntity
    {
        DateTime LastUpdatedDate { get; set; }
        string LastUpdatedBy { get; set; }
        DateTime CreatedDate { get; set; }
        string CreatedBy { get; set; }
    }
}
