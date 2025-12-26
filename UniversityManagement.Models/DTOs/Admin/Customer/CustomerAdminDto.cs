using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityManagement.Common.Helpers;
using UniversityManagement.Common;
using UniversityManagement.Common.Extensions;
using System.ComponentModel;

namespace UniversityManagement.Models.DTOs.Admin.Customer
{
    public class CustomerAdminDto
    {
        [SkipProperty]
        public Guid Id { get; set; }
        [DisplayName("Mã khách hàng")]
        public int CustomerCode { get; set; }
        [SkipProperty]
        public string UserId { get; set; }
        [DisplayName("Họ tên")]
        public string FullName { get; set; }
		[DisplayName("Ngày sinh")]
		public string DOB { get; set; }
		[DisplayName("Giới tính")]
		public string Gender { get; set; }
		[DisplayName("Địa chỉ")]
		public string Address { get; set; }
		[DisplayName("Số CMT/CCCD")]
		public string IdNumber { get; set; }
		[DisplayName("Số điện thoại")]
        public string PhoneNumber { get; set; }
        [DisplayName("UserName")]
        public string UserName { get; set; }
        [DisplayName("Thời gian tạo TK")]
        public string CreatedDate { get; set; }
        [DisplayName("Thời gian login cuối")]
        public string LastLogin { get; set; }
        [DisplayName("Email")]
        public string Email { get; set; }
        [DisplayName("Mã cif MB")]
        public string MBCif { get; set; }
    }
    public class CustomerAdminExportDto : CustomerAdminDto
    {
		[DisplayName("STT")]
		public int STT { get; set; }
    }


	public class CustomerFamilyAdminDto
    {
        [DisplayName("Họ tên")]
        public string FullName { get; set; }
        [DisplayName("Ngày sinh")]
        public string DOB { get; set; }
        [DisplayName("Giới tính")]
        public string GenderString { get; set; }
        [DisplayName("Số điện thoại")]
        public string PhoneNumber { get; set; }
        [DisplayName("CMT/CCCD")]
        public string IdNumber { get; set; }
        [DisplayName("Địa chỉ")]
        public string Address { get; set; }
        [DisplayName("Mối quan hệ")]
        public string RelationshipString{ get; set; }
    }

    public class CustomerPoliciesAdminDto
    {
        [DisplayName("Mã hợp đồng")]
        public string Code { get; set; }
        [DisplayName("Sản phẩm")]
        public string ProductName { get; set; }
        [DisplayName("Gói sản phẩm")]
        public string ProductPackName { get; set; }
        [DisplayName("Ngày hiệu lực")]    
        public string EffectiveDate { get; set; }
        [DisplayName("Chu kỳ")]
        public string Cycle { get; set; }
        [DisplayName("Phí bảo hiểm")]
        public string Amount { get; set; }
        [DisplayName("Trạng thái")]
        public string Status { get; set; }
    }

    public class CustomerOrdersAdminDto
    {
        public int Id { get; set; }
        [DisplayName("Sản phẩm")]
        public string ProductName { get; set; }
        [DisplayName("Gói sản phẩm")]
        public string ProductPackName { get; set; }
        [DisplayName("Ngày mua")]
        public string CreatedDate { get; set; }
        [DisplayName("Chu kỳ")]
        public string Cycle { get; set; }
        [DisplayName("Phí bảo hiểm")]
        public string Amount { get; set; }
        [DisplayName("Trạng thái")]
        public string Status { get; set; }
    }
}
