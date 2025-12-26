using System.ComponentModel.DataAnnotations;
using UniversityManagement.Common;
using UniversityManagement.Models.Resources;

namespace UniversityManagement.Models
{
    public class NewUserViewModel
    {
        [Required(ErrorMessageResourceName = "FieldEmpty", ErrorMessageResourceType = typeof(ValidationMessages))]
        [MaxLength(255, ErrorMessage = "Họ không được dài quá 255 ký tự.")]
        public string FullName { get; set; }

        public string DOB { get; set; }
        public Gender Gender { get; set; }
        public string PhoneNumber { get; set; }

        [Required(ErrorMessageResourceName = "FieldEmpty", ErrorMessageResourceType = typeof(ValidationMessages))]
        [Display(Name = "EmailAddress", ResourceType = typeof(UniversityManagement.Models.Resources.Common))]
        [MaxLength(255, ErrorMessage = "Email không được dài quá 255 ký tự.")]
        public string Email { get; set; }

        [Required(ErrorMessageResourceName = "FieldEmpty", ErrorMessageResourceType = typeof(ValidationMessages))]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{6,256}$", ErrorMessageResourceName = "PasswordInvalid", ErrorMessageResourceType = typeof(ValidationMessages))]
        [DataType(DataType.Password)]
        [Display(Name = "Password", ResourceType = typeof(UniversityManagement.Models.Resources.Common))]
        [MaxLength(255, ErrorMessage = "Mật khẩu phải gồm ít nhất 6 ký tự chữ hoa/chữ thường, số và ký tự đặc biệt, không bao gồm khoảng trắng.")]
        public string Password { get; set; }

        [Required(ErrorMessageResourceName = "FieldEmpty", ErrorMessageResourceType = typeof(ValidationMessages))]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{6,256}$", ErrorMessageResourceName = "PasswordInvalid", ErrorMessageResourceType = typeof(ValidationMessages))]
        [DataType(DataType.Password)]
        [Display(Name = "Password", ResourceType = typeof(UniversityManagement.Models.Resources.Common))]
        [MaxLength(255, ErrorMessageResourceName = "PasswordInvalid", ErrorMessageResourceType = typeof(ValidationMessages))]
        [Compare("Password", ErrorMessage = "Mật khẩu không đúng. Vui lòng nhập lại!")]
        public string Confirmpassword { get; set; }

        [Display(Name = "Nhóm quyền")]
        public string Role { get; set; }
        public string ParentId { get; set; }
        public int ClassId { get; set; }
        public string AcademicYear { get; set; }
        //[Display(Name = "Đối tác")]
        //public string PartnerId { get; set; }

    }

}
