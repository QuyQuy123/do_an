using System.Collections.Generic;
using System.ComponentModel;
using UniversityManagement.Common.Extensions;

namespace UniversityManagement.Models.DTOs.Admin.Article
{
    public class FAQAdminDto
    {
        [SkipProperty]
        public int Id { get; set; }
        [DisplayName("Câu hỏi")] 
        public string Title { get; set; }
        [DisplayName("Trả lời")]
        public string Content { get; set; }
        [DisplayName("Ngày tạo")]
        public string CreatedDate { get; set; }
        [DisplayName("Kênh áp dụng")]
        public List<string> Platforms { get; set; }
    }
}
