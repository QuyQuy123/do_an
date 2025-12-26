using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityManagement.Models.DTOs.Admin.Article
{
    public class ArticleAdminDto
    {
        [DisplayName("Mã bài viết")]
        public int Id { get; set; }
        [DisplayName("Tiêu đề")]
        public string Title { get; set; }
        [DisplayName("Mô tả ngắn")]
        public string ShortDescription { get; set; }
        [DisplayName("Chuyên mục")]
        public string Category { get; set; }
        [DisplayName("Người tạo")]
        public string CreatedBy { get; set; }
        [DisplayName("Ngày tạo")]
        public string CreatedDate { get; set; }
        [DisplayName("Ngày đăng")]
        public string PostDate { get; set; }
        [DisplayName("Kênh áp dụng")]
        public List<string> PlatformIds { get; set; }
    }
}
