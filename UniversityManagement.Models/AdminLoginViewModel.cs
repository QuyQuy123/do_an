using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using UniversityManagement.Models.Resources;
using static UniversityManagement.Common.Constants;

namespace UniversityManagement.Models
{
    public class AdminLoginViewModel
    {
        public AdminLoginViewModel()
        {
            ListUserType = new List<SelectListItem>()
            {
             new SelectListItem() { Value=RoleName.Admin, Text= "Admin" },
            };
        }

        [Required(ErrorMessageResourceName = "EmailNotEmpty", ErrorMessageResourceType = typeof(ValidationMessages))]
        [Display(Name = "EmailAddress", ResourceType = typeof(UniversityManagement.Models.Resources.Common))]
        [EmailAddress(ErrorMessageResourceName = "EmailInvalid", ErrorMessageResourceType = typeof(ValidationMessages))]
        public string UserName { get; set; }

        [Required(ErrorMessageResourceName = "PasswordNotEmpty", ErrorMessageResourceType = typeof(ValidationMessages))]
        //[RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z])(?=.*[#?!@$%^&*-]).{6,}$", ErrorMessageResourceName = "PasswordInvalid", ErrorMessageResourceType = typeof(ValidationMessages))]
        [DataType(DataType.Password)]
        [Display(Name = "Password", ResourceType = typeof(UniversityManagement.Models.Resources.Common))]
        public string Password { get; set; }

        [Display(Name = "RememberMe", ResourceType = typeof(UniversityManagement.Models.Resources.Common))]
        public bool RememberMe { get; set; }

        public string UserType { get; set; }
        public List<SelectListItem> ListUserType { get; set; }

    }
}
