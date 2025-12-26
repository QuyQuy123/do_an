using System;
using System.ComponentModel.DataAnnotations;
using UniversityManagement.Common.Data.Repositories;
using UniversityManagement.Common.Extensions;

namespace UniversityManagement.Data.Models.Base
{
    [DisableAuditing]
    public class BaseTrackedEntity : ITrackedEntity
    {
        public DateTime LastUpdatedDate { get; set; }
        public string LastUpdatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }
    }
}
