using MimeTypes;
using Minio;
using Minio.DataModel.Args;
using ProtoBuf.Grpc;
using Serilog;
using Services.CDNApi.Extensions;
using Services.CDNApi.Helper;
using Services.CDNApi.Models;
using System.Net;
using System.Web;
using static Shared.Proto.CDNProto;

namespace Services.CDNApi.Services
{
	public interface ICDNService : ICDNProtoService
	{

	}

	public class CDNService : ICDNService
	{
		private IMinioClient _minIOClient;
		private static MinIoConfig _minIoConfig;
		private readonly IConfiguration _configuration;

		public CDNService(IConfiguration configuration)
		{
			_configuration = configuration;
			_minIoConfig = configuration.GetSection("MinIO").Get<MinIoConfig>();
		}
		private void InitMinIOClient()
		{
			var endpoint = _minIoConfig.Endpoint;
			var accessKey = _minIoConfig.AccessKey;
			var secretKey = _minIoConfig.SecretKey;
			var region = _minIoConfig.Region;
			var secure = _minIoConfig.Secure;
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11;
			_minIOClient = new MinioClient()
					.WithEndpoint(endpoint)
					.WithCredentials(accessKey, secretKey)
					.WithSSL(secure)
					.WithRegion(region)
					.Build();
		}
		public async Task<BaseUploadFileResponse> PublicUploadFiles(List<IFormFile> files, CallContext context = default)
		{
			var result = await UploadFiles(BucketUploadType.PublicBucket, files);
			if (result == null)
				return new BaseUploadFileResponse() { Message = "Upload public file thất bại" };
			return new BaseUploadFileResponse() { Succeeded = true, FilesResult = result };
		}
		public async Task<BaseUploadFileResponse> PrivateUploadFiles(List<IFormFile> files, CallContext context = default)
		{
			var result = await UploadFiles(BucketUploadType.PrivateBucket, files);
			if (result == null)
				return new BaseUploadFileResponse() { Message = "Upload private file thất bại" };
			return new BaseUploadFileResponse() { Succeeded = true, FilesResult = result };
		}

		public async Task<BaseUploadFileResponse> UserUploadFiles(List<IFormFile> files, string userId, CallContext context = default)
		{
			var result = await UploadFiles(BucketUploadType.UserBucket, files, userId);
			if (result == null)
				return new BaseUploadFileResponse() { Message = "Upload user file thất bại" };
			return new BaseUploadFileResponse() { Succeeded = true, FilesResult = result };
		}
		public async Task<MemoryStream> PrivateGetFile(string fileName, CallContext context = default)
		{
			var bucketName = _minIoConfig.PrivateBucket;
			fileName = fileName.TrimStart('/').ToLower();
			if (fileName.StartsWith(bucketName.ToLower()))
			{
				fileName = fileName.Substring(bucketName.Length);
				fileName = fileName.TrimStart('/').ToLower();
			}
			return await GetObject(BucketUploadType.PrivateBucket, fileName);
		}

		public async Task<MemoryStream> GetFileByUser(string fileName, string userId, CallContext context = default)
		{
			var checkCurrentUserUpload = _minIoConfig.UserBucket + "/" + userId;
			fileName = fileName.TrimStart('/');
			if (!fileName.ToLower().StartsWith(checkCurrentUserUpload.ToLower()))
			{
				throw new Exception("Không có quyền truy cập file");
			}
			var bucketName = _minIoConfig.UserBucket;
			if (fileName.StartsWith(bucketName.ToLower()))
			{
				fileName = fileName.Substring(bucketName.Length);
				fileName = fileName.TrimStart('/').ToLower();
			}
			return await GetObject(BucketUploadType.UserBucket, fileName);
		}
		public async Task<string> GetFilePathFromUrl(string url, string paramName = null, CallContext context = default)
		{
			Uri myUri = new Uri(url);
			paramName = paramName ?? "filePath";
			string data = HttpUtility.ParseQueryString(myUri.Query).Get(paramName);
			return data;
		}

		public (string, string) GetFileInfoByPath(string filePath, CallContext context = default)
		{
			var fileName = Path.GetFileName(filePath);
			var contentType = MimeTypeMap.GetMimeType(fileName);
			return (fileName, contentType);
		}

		private async Task<string> PutObjectToMinIO(BucketUploadType type, IFormFile file, string userId)
		{
			using var fileStream = new MemoryStream();
			await file.CopyToAsync(fileStream);
			//await ValidateUploadMinio(type, file.FileName, fileStream);
			var currentDate = DateTime.Now;
			var unixTimestamp = (int)DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalSeconds;
			var fileName = Path.GetFileName(file.FileName);
			var bucketName = "";
			switch (type)
			{
				case BucketUploadType.PublicBucket:
					bucketName = _minIoConfig.PublicBucket;
					break;
				case BucketUploadType.PrivateBucket:
					bucketName = _minIoConfig.PrivateBucket;
					break;
				case BucketUploadType.UserBucket:
					bucketName = _minIoConfig.UserBucket;
					break;
				default:
					throw new ArgumentOutOfRangeException(nameof(type));
			}
			var objectName = CdnHelper.AppendToURL(userId, currentDate.Year.ToString(),
				currentDate.Month.ToString(), currentDate.Day.ToString(), unixTimestamp.ToString() + "_" + fileName);
			var contentType = MimeTypeMap.GetMimeType(fileName);

			// ensure client is init 
			if (_minIOClient == null)
			{
				InitMinIOClient();
			}
			// Make a bucket on the server, if not already present.
			var beArgs = new BucketExistsArgs()
				.WithBucket(bucketName);

			bool found = await _minIOClient.BucketExistsAsync(beArgs);

			if (!found)
			{
				var mbArgs = new MakeBucketArgs()
					.WithBucket(bucketName);
				await _minIOClient.MakeBucketAsync(mbArgs);
			}
			
			fileStream.Position = 0;
			// Upload a file to bucket.
			var putObjectArgs = new PutObjectArgs()
				.WithBucket(bucketName)
				.WithObject(objectName)
				.WithStreamData(fileStream)
				.WithObjectSize(fileStream.Length)
				.WithContentType(contentType);
			await _minIOClient.PutObjectAsync(putObjectArgs);


			return objectName;
		}

		private async Task<MemoryStream> GetObject(BucketUploadType type, string objectName)
		{

			var endpoint = _minIoConfig.Endpoint;
			var bucketName = "";
			switch (type)
			{
				case BucketUploadType.PublicBucket:
					bucketName = _minIoConfig.PublicBucket;
					break;
				case BucketUploadType.PrivateBucket:
					bucketName = _minIoConfig.PrivateBucket;
					break;
				case BucketUploadType.UserBucket:
					bucketName = _minIoConfig.UserBucket;
					break;
				default:
					throw new ArgumentOutOfRangeException(nameof(type));
			}
			// ensure client is init 
			if (_minIOClient == null)
			{
				InitMinIOClient();
			}
			var streamResult = new MemoryStream();
			// get a file to bucket.
			var getObjectArgs = new GetObjectArgs()
				.WithBucket(bucketName)
				.WithObject(objectName)
				.WithCallbackStream((stream) =>
				{
					stream.CopyTo(streamResult);
				});
			await _minIOClient.GetObjectAsync(getObjectArgs);
			streamResult.Position = 0;
			return streamResult;
		}

		private async Task<List<FileUploadDto>> UploadFiles(BucketUploadType publicBucket, List<IFormFile> files, string userId = "")
		{
			try
			{
				var result = new List<FileUploadDto>();
				if (files != null && files.Any())
				{
					foreach (var file in files)
					{
						var objectName = await PutObjectToMinIO(publicBucket, file, userId);
						var endpoint = string.Empty;
						var bucketName = string.Empty;
						switch (publicBucket)
						{
							case BucketUploadType.PublicBucket:
								endpoint = _minIoConfig.EndpointPublicReadUrl;
								bucketName = _minIoConfig.PublicBucket;
								break;
							case BucketUploadType.PrivateBucket:
								endpoint = _minIoConfig.EndpointPremisionReadUrl;
								bucketName = _minIoConfig.PrivateBucket;
								break;
							case BucketUploadType.UserBucket:
								endpoint = _minIoConfig.EndpointUserReadUrl;
								bucketName = _minIoConfig.UserBucket;
								break;
						}
						result.Add(new FileUploadDto() { FileName = file.FileName, FileUrl = CdnHelper.AppendToURL(endpoint, bucketName, objectName) });
					};
					return result;
				}
				return null;
			}
			catch (Exception ex)
			{
				Log.Error("Upload file thất bại, ex: {@ex}", ex);
				return null;
			}
		}
		private async Task ValidateUploadMinio(BucketUploadType type, string fileName, Stream fileStream)
		{
			var listFileAllow = new List<string>();
			double fileSizeInMb = 0D;
			switch (type)
			{
				case BucketUploadType.PublicBucket:
					listFileAllow = _minIoConfig.ListPublicBucketFileType;
					fileSizeInMb = _minIoConfig.PublicBucketFileSizeInMb;
					break;
				case BucketUploadType.PrivateBucket:
					listFileAllow = _minIoConfig.ListPrivateBucketFileType;
					fileSizeInMb = _minIoConfig.PrivateBucketFileSizeInMb;
					break;
				case BucketUploadType.UserBucket:
					listFileAllow = _minIoConfig.ListUserBucketFileType;
					fileSizeInMb = _minIoConfig.UserBucketFileSizeInMb;
					break;
				default:
					throw new ArgumentOutOfRangeException(nameof(type));
					break;
			}

			var fileSize = fileStream.Length.ToSize(FileExtensions.SizeUnits.MB);
			if (fileSize > fileSizeInMb)
			{
				throw new Exception($"Dung lượng file không hợp lệ, vui lòng tải file với dung lượng nhỏ hơn {fileSizeInMb} MB");
			}

			var fileExtension = Path.GetExtension(fileName).ToLower();
			if (!listFileAllow.Contains(fileExtension))
			{
				throw new Exception($"Loại file upload không hợp lệ, vui lòng tải lên với định dạng file sau: {string.Join(", ", listFileAllow)}");
			}

			if (!FileExtensions.CheckFileExtentionMagicHeader(new List<string>() { fileExtension }, fileStream))
			{
				throw new Exception($"Định dạng file đã bị thay đổi, vui lòng tải lên file với định dạng nguyên bản: {string.Join(", ", listFileAllow)}");
			}
		}
	}
}
