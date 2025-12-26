using System.ComponentModel.DataAnnotations;
using UniversityManagement.Models.Resources;
using static UniversityManagement.Common.Helpers.AttributeHelper;

namespace UniversityManagement.Models.Client
{
    [ValidateSQLInjectionValue]
    public class LoginViewModel
    {
        [Required]
        [Display(Name = "Tên đăng nhập")]
        [MaxLength(255, ErrorMessage = "Tên đăng nhập quá dài.")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Mật khẩu để trống.")]
        [RegularExpression(@"^[0-9]{6}$", ErrorMessageResourceName = "PasswordInvalid", ErrorMessageResourceType = typeof(ValidationMessages))]
        [DataType(DataType.Password)]
        [Display(Name = "Mật khẩu")]
        [MaxLength(255, ErrorMessageResourceName = "PasswordInvalid", ErrorMessageResourceType = typeof(ValidationMessages))]
        public string Password { get; set; }
        public bool IsCaptcha { get; set; }

        [Display(Name = "Giữ đăng nhập")]
        public bool RememberMe { get; set; }
    }
}
