using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityManagement.Common;

namespace UniversityManagement.Models.DTOs.Client.File
{
	public class IdCardDto
	{
		public string CitizenIdNo { get; set; }
		public string OldIdNo { get; set; }
		public string FullName { get; set; }
		public DateTime? DateOfBirth { get; set; }
		public Gender SexInfo { get; set; }
		public string Address { get; set; }
		public DateTime? IssueDate { get; set; }
	}
}
