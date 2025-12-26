using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityManagement.Common.Extensions;

namespace UniversityManagement.Models.DTOs.Admin.Promotion
{
    public class PromotionUserTargetAdminDto
    {
        [SkipProperty]
        public int Id { get; set; }
        [DisplayName("UserName")]
        public string UserName { get; set; }
        [DisplayName("MbCif")]
        public string MbCif { get; set; }
        [DisplayName("Điều kiện")]
        public bool IsIgnore { get; set; }
    }
}
