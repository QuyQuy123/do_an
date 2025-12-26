using System.ComponentModel.DataAnnotations;
using UniversityManagement.Models.Resources;

namespace UniversityManagement.Models
{
    public class ResetPasswordViewModel
    {
        [Required]
        public string UserName { get; set; }
        public string OTP { get; set; }
    }
}
