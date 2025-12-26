using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityManagement.Common.Extensions;

namespace UniversityManagement.Models.DTOs.Admin.Article
{
    public class BannerAdminDto
    {
        [SkipProperty]
        public Guid Id { get; set; }
        [DisplayName("Mã Banner")]
        public string Code { get; set; }
        [DisplayName("Tiêu đề")]
        public string Title { get; set; }
        [DisplayName("Loại banner")]
        public int? LocationDisplay { get; set; }
        [DisplayName("Kênh áp dụng")]
        public List<string> PlatformIds { get; set; }
    }

    public class OrderBannerAdminDto
    {
        [SkipProperty]
        public Guid Id { get; set; }
        [DisplayName("Mã Banner")]
        public string Code { get; set; }
        [DisplayName("Tiêu đề")]
        public string Title { get; set; }
    }
}
