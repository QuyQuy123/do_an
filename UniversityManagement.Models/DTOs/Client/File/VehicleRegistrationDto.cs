using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityManagement.Common;

namespace UniversityManagement.Models.DTOs.Client.File
{
	public class VehicleRegistrationDto
    {
		public string Id { get; set; }
		public string Url { get; set; }
		public string OwnerFullName { get; set; }
		public string OwnerAddress { get; set; }
		public string Brand { get; set; }
		public string Model { get; set; }
		public string Type { get; set; }
		public string Color { get; set; }
		public string EngineNumber { get; set; }
		public string ChassisNumber { get; set; }
		public int? Weight { get; set; }
		public int? Seats { get; set; }
		public string NumberPlate { get; set; }
		public DateTime RegistrationDate { get; set; }

		public bool IsNullData()
		{
			if (
				string.IsNullOrEmpty(Id) &&
				string.IsNullOrEmpty(Url) &&
				string.IsNullOrEmpty(OwnerFullName) &&
				string.IsNullOrEmpty(OwnerAddress) &&
				string.IsNullOrEmpty(Brand) &&
				string.IsNullOrEmpty(Type) &&
				string.IsNullOrEmpty(Color) &&
				string.IsNullOrEmpty(ChassisNumber) &&
				string.IsNullOrEmpty(EngineNumber) &&
				string.IsNullOrEmpty(Model) &&
				!Weight.HasValue && !Seats.HasValue && RegistrationDate == DateTime.MinValue
				)
				return true;
			return false;
		}
	}
}
