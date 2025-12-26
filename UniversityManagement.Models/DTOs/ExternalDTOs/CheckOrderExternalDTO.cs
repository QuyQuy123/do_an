using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityManagement.Models.DTOs.ExternalDTOs
{
	public class CheckOrderExternalDTO
	{
		public string Code { get; set; }
		public string Description { get; set; }
		public string ExpiredDate { get; set; }
	}
}
