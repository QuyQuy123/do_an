using System;
using System.ComponentModel;
using UniversityManagement.Common.Extensions;

namespace UniversityManagement.Models.DTOs.Admin.Authorize
{
    public class RoleAdminDto
    {
        [SkipProperty]
        public Guid Id { get; set; }
        [DisplayName("Tên nhóm quyền")]        
        public string Name { get; set; }
        [DisplayName("Người tạo")]
        public string CreatedByName { get; set; }
        [DisplayName("Ngày tạo")]
        public string CreatedDate { get; set; }
        [DisplayName("Sửa đổi lần cuối bởi")]
        public string LastUpdatedByName { get; set; }
        [DisplayName("Ngày sửa đổi lần cuối")]
        public string LastUpdatedDate { get; set; }
        [DisplayName("Số lượng người dùng")]
        public int UserCount { get; set; }
        [DisplayName("Active")]
        public bool Active { get; set; }
    }
}
