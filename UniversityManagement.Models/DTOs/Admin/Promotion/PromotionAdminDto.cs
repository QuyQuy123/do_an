using System.Collections.Generic;
using System.ComponentModel;
using System.Text.Json.Serialization;
using UniversityManagement.Common.Extensions;
using UniversityManagement.Data.Models;

namespace UniversityManagement.Models.DTOs.Admin.Promotion
{
    public class PromotionAdminDto
    {
        [SkipProperty]
        public int Id { get; set; }
        [DisplayName("Mã CTKM")]
        public string Code { get; set; }
        [DisplayName("Tên CTKM")]
        public string Name { get; set; }
        [DisplayName("Sản phẩm áp dụng")]
        public string ProductApply { get; set; }
        [DisplayName("Gói dịch vụ áp dụng")]
        public string ServicePackApply { get; set; }
        [DisplayName("Ngày bắt đầu")]
        public string StartDate { get; set; }
        [DisplayName("Ngày kết thúc")]
        public string EndDate { get; set; }
        [DisplayName("Voucher đã SD")]
        public int VoucherUsing { get; set; }
        [DisplayName("Voucher chưa SD")]
        public int VoucherLeft { get; set; }
        [DisplayName("Loại")]
        public string PromotionType { get; set; }
        [DisplayName("Nguồn")]
        public string Source { get; set; }
        [DisplayName("Active")]
        public bool Status { get; set; }
        [SkipProperty]
        public int TotalVoucher { get; set; }
    }
}
