using System.ComponentModel.DataAnnotations;
using UniversityManagement.Common;
using UniversityManagement.Models.Resources;
using static UniversityManagement.Common.Helpers.AttributeHelper;

namespace UniversityManagement.Models.Client
{

    [ValidateSQLInjectionValue]

    public class APICreateCustomerViewModel
    {
        public string PhoneNumber { get; set; }
        public string GiveName { get; set; }
        public string DOB { get; set; }
        public string Gender { get; set; }
        public string Email { get; set; }
        public string IdNumber { get; set; }
        public string Address { get; set; }
    }
    [ValidateSQLInjectionValue]
    public class CreateSimpleCustomerViewModel
    {
        [Required(ErrorMessageResourceName = "FieldEmpty", ErrorMessageResourceType = typeof(ValidationMessages))]
        [Display(Name = "PhoneNumber", ResourceType = typeof(UniversityManagement.Models.Resources.Common))]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessageResourceName = "FieldEmpty", ErrorMessageResourceType = typeof(ValidationMessages))]
        [Display(Name = "FullName", ResourceType = typeof(UniversityManagement.Models.Resources.Common))]
        public string GiveName { get; set; }
        public string FullName { get; set; }

        public string DOB { get; set; }

        public Gender Gender { get; set; }

        [Display(Name = "EmailAddress", ResourceType = typeof(UniversityManagement.Models.Resources.Common))]
        [EmailAddress(ErrorMessageResourceName = "FieldFormat", ErrorMessageResourceType = typeof(ValidationMessages))]
        public string Email { get; set; }

        public string IdNumber { get; set; }

        public string Address { get; set; }
        public string UserName { get; set; }
    }
}
