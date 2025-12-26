using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace UniversityManagement.Models
{
    public class SetRoleViewModel
    {
        [Required, MaxLength(250)]
        public string RoleName { get; set; }
        public List<string> Users { get; set; }
    }

}
