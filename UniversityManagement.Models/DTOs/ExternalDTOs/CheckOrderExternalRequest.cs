using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityManagement.Models.DTOs.ExternalDTOs
{

	public class CheckOrderExternalRequest
	{
        /// <summary>
        /// Thông tin khách hàng
        /// </summary>
		public CheckOrderExternalCustomer Customer { get; set; }
        
        /// <summary>
        /// Thông tin sản phẩm
        /// </summary>
        public CheckOrderExternalProduct Product { get; set; }

		public string CheckSum { get; set; }
		public string RequestId { get; set; }
	}

    public class CheckOrderExternalCustomer
	{
		/// <summary>
		/// Mã khách hàng
		/// </summary>
		[Required]
        [MaxLength(50)]
        public string Code { get; set; }
		/// <summary>
		/// Họ tên khách hàng
		/// </summary>
		[MaxLength(50)]
		public string FullName { get; set; }
		/// <summary>
		/// Ngày sinh khách hàng
		/// </summary>
		[MaxLength(8)]
		public string DOB { get; set; }
		/// <summary>
		/// Số CMND/CCCD khách hàng
		/// </summary>
		[MaxLength(12)]
		public string IdNumber { get; set; }
		/// <summary>
		/// Số điện thoại khách hàng
		/// </summary>
		[MaxLength(10)]
        public string PhoneNumber { get; set; }
		/// <summary>
		/// Địa chỉ khách hàng
		/// </summary>
		[MaxLength(100)]
        public string Address { get; set; }
		/// <summary>
		/// Giới tính khách hàng (M/F)
		/// </summary>
		[MaxLength(1)]
        public string Gender { get; set; }
		/// <summary>
		/// Địa chỉ email khách hàng	
		/// </summary>
		[MaxLength(50)]
        public string Email { get; set; }
    }
    
    public class CheckOrderExternalProduct
	{
		/// <summary>
		/// Mã sản phẩm
		/// </summary>
		[Required]
		[MaxLength(10)]
		public string ProductCode { get; set; }
		/// <summary>
		/// Chu kỳ thanh toán (D/W/M/Y)
		/// </summary>
		[MaxLength(10)]
		[Required]
		public string CycleType { get; set; }
		/// <summary>
		/// Mã gói sản phẩm
		/// </summary>
		[MaxLength(10)]
		[Required]
        public string ProductPackCode { get; set; }
		/// <summary>
		/// Mã CTKM, nếu có
		/// </summary>
		[MaxLength(20)]
		public string CampainCode { get; set; }
	}
}
