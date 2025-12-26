using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityManagement.Models.DTOs.Client.Captcha
{
	public class JigsawPuzzleMResponse
	{
		public string Id { get; set; } = Guid.NewGuid().ToString();
		public string BackgroundImage { get; set; }
		public string MissingPieceImage { get; set; }
		public int X { get; set; }
		public int Y { get; set; }
	}

	public class JigsawPuzzle
	{
		public string PartitionKey { get; set; }
		public string Id { get; set; }
		public int X { get; set; }
		public int Y { get; set; }
		public DateTimeOffset CreatedAt { get; set; }
	}

	public class VerifyImageRequest
	{
		public string Id { get; set; }
		public string UserName { get; set; }
		public int X { get; set; }
	}
}
