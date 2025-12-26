using UniversityManagement.Data.Models.Base;

namespace UniversityManagement.Data.Models
{
    public class Permission : BasePersistentTrackedEntity
    {
        public string DisplayName { get; set; }
        public string GroupName { get; set; }
        public string Group { get; set; }
        public string Type { get; set; }
        public string Value { get; set; }

    }
}
