using System.Collections.Generic;

namespace UniversityManagement.Models
{
    public class CreateRoleViewModel
    {
        public RoleModel RoleGroup { get; set; }
        public List<string> Roles { get; set; }
    }
}
