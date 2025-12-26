using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityManagement.Common.Extensions;

namespace UniversityManagement.Models.DTOs.Admin.Comment
{
    public class CommentAdminDto
    {
        [SkipProperty]
        public Guid Id { get; set; }
        [DisplayName("Tên khách hàng")]
        public string CustomerName { get; set; }
        [DisplayName("Mã loại danh mục")]
        public string CategoryCode { get; set; }
        [DisplayName("Loại danh mục")]
        public string CategoryType { get; set; }
        [DisplayName("Tên sản phẩm")]
        public string ProductName { get; set; }
        [DisplayName("Nội dung")]
        public string Content { get; set; }
        [DisplayName("Người tạo")]
        public string CreatedBy { get; set; }
        [DisplayName("Ngày tạo")]
        public string CreatedDate { get; set; }
        [DisplayName("Active")]
        public bool Active { get; set; }
    }
}
