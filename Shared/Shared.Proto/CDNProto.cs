using Microsoft.AspNetCore.Http;
using ProtoBuf.Grpc;
using System.Runtime.Serialization;
using System.ServiceModel;

namespace Shared.Proto
{
    public class CDNProto
    {
		[DataContract]
		public class BaseUploadFileResponse
		{
			[DataMember(Order = 1)]
			public bool Succeeded { get; set; }

			[DataMember(Order = 2)]
			public string Message { get; set; }

			[DataMember(Order = 3)]
			public List<FileUploadDto> FilesResult { get; set; }
		}

		[DataContract]
		public class FileUploadDto
		{
			[DataMember(Order = 1)]
			public string FileName { get; set; }

			[DataMember(Order = 2)]
			public string FileUrl { get; set; }
		}

		[ServiceContract]
        public interface ICDNProtoService
        {
            [OperationContract]
            Task<BaseUploadFileResponse> PublicUploadFiles(List<IFormFile> Files, CallContext context = default);

            [OperationContract]
            Task<BaseUploadFileResponse> PrivateUploadFiles(List<IFormFile> Files, CallContext context = default);

            [OperationContract]
            Task<BaseUploadFileResponse> UserUploadFiles(List<IFormFile> Files, string userId, CallContext context = default);

   //         [OperationContract]
   //         Task<string> GetFilePathFromUrl(string url, string paramName = null, CallContext context = default);

   //         [OperationContract]
   //         Task<MemoryStream> PrivateGetFile(string fileName, CallContext context = default);

   //         [OperationContract]
   //         Task<MemoryStream> GetFileByUser(string fileName, string userId, CallContext context = default);

			//[OperationContract]
			//(string, string) GetFileInfoByPath(string filePath, CallContext context = default); 

        }
    }
}