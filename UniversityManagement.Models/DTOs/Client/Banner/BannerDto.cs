using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityManagement.Models.DTOs.Client.Banner
{
	public class BannerDto
	{
		public Guid Id { get; set; }
		public string Code { get; set; }
		public string Title { get; set; }
		public string Link { get; set; }
		public string ImageMobileUrl { get; set; }
		public string ImageDesktopUrl { get; set; }
		public int? LocationDisplay { get; set; }
	}
}
