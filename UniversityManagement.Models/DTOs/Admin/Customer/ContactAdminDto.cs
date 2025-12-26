using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityManagement.Common.Extensions;

namespace UniversityManagement.Models.DTOs.Admin.Customer
{
    public class ContactAdminDto
    {
        [SkipProperty]
        public int Id { get; set; }
        [DisplayName("Họ và tên")]
        public string FullName { get; set; }
        [DisplayName("Số điện thoại")]
        public string PhoneNumber { get; set; }
        [DisplayName("Email")]
        public string Email { get; set; }
        [DisplayName("Nội dung")]
        public string Content { get; set; }
    }
}
