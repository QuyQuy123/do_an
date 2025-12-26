using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityManagement.Common.Extensions;

namespace UniversityManagement.Models.DTOs.Admin.Popup
{
    public class PopupAdminDto
    {
        [SkipProperty]
        public Guid Id { get; set; }
        [DisplayName("Mã Popup")]
        public string Code { get; set; }
        [DisplayName("Kênh áp dụng")]
        public List<string> PlatformIds { get; set; }
        [DisplayName("Kênh liên kết")]
        public string LinkSource { get; set; }
        [DisplayName("Thời gian bắt đầu")]
        public string StartDate { get; set; }
        [DisplayName("Thời gian kết thúc")]
        public string EndDate { get; set; }
        [DisplayName("Trạng thái")]
        public bool Active { get; set; }
    }
}
