using Microsoft.AspNetCore.Mvc;
using Serilog;
using Services.CDNApi.Models.Dtos;
using Services.CDNApi.Services;
using static Shared.Proto.CDNProto;

namespace Services.CDNApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CDNController : ControllerBase
    {
        private readonly ICDNService _cdnService;

        public CDNController(ICDNService cdnService)
        {
            _cdnService = cdnService;
		}
		[HttpPost("UploadPublicFile")]
		public async Task<BaseUploadFileResponse> UploadPublicFile()
        {
			try
			{
				var files = Request?.Form?.Files?.ToList() ?? null;
				if (files == null)
					return new BaseUploadFileResponse() { Message = "File upload không tồn tại"};
				return await _cdnService.PublicUploadFiles(files);
			}
			catch (Exception ex) 
			{
				Log.Error("Upload public file error, ex: {@ex}", ex);
				return new BaseUploadFileResponse() { Message = $"Có lỗi trong quá trình upload, {ex.Message}"};
			}

		}
		[HttpPost("UploadPrivateFile")]
		public async Task<BaseUploadFileResponse> UploadPrivateFile()
		{
			try
			{
				var files = Request?.Form?.Files?.ToList() ?? null;
				if (files == null)
					return new BaseUploadFileResponse() { Message = "File upload không tồn tại" };
				return await _cdnService.PrivateUploadFiles(files);
			}
			catch (Exception ex)
			{
				Log.Error("Upload private file error, ex: {@ex}", ex);
				return new BaseUploadFileResponse() { Message = $"Có lỗi trong quá trình upload, {ex.Message}" };
			}
		}
		[HttpPost("UploadUserFile")]
		public async Task<BaseUploadFileResponse> UploadUserFile(string userId)
		{
			try
			{
				var files = Request?.Form?.Files?.ToList() ?? null;
				if (files == null || string.IsNullOrEmpty(userId))
					return new BaseUploadFileResponse() { Message = "File upload không tồn tại" };
				return await _cdnService.UserUploadFiles(files, userId);
			}
			catch (Exception ex)
			{
				Log.Error("Upload user file file error, ex: {@ex}", ex);
				return new BaseUploadFileResponse() { Message = $"Có lỗi trong quá trình upload, {ex.Message}" };
			}
		}
	}
}