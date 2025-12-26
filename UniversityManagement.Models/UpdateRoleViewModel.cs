using System.Collections.Generic;

namespace UniversityManagement.Models
{
    public class UpdateRoleViewModel
    {
        public RoleModel RoleGroup { get; set; }
        public List<string> Roles { get; set; }
        public List<string> Users { get; set; }
    }
}
