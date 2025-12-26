namespace Services.CDNApi.Models.Dtos
{
	public class BaseUploadFileResponse1
	{
		public bool Succeeded { get; set; }
		public string Message { get; set; }
		public List<FileUploadDto1> FilesResult { get; set; }
	}

	public class FileUploadDto1
	{
		public string FileName { get; set; }
		public string FileUrl { get; set; }
	}
}
