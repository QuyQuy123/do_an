using System.ComponentModel.DataAnnotations;

namespace UniversityManagement.Models.Client
{
    public class ForgotCustomerPasswordViewModel
    {
        [RegularExpression(@"^(0[0-9]{9})$")]
        public string PhoneNumber { get; set; }
    }
}
