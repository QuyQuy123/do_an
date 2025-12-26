using Microsoft.AspNetCore.Http;
using ProtoBuf.Grpc;
using System.Runtime.Serialization;
using System.ServiceModel;

namespace Shared.Proto
{
    public class SmsProto
    {
        [DataContract]
        public class PushSMSRequest
        {
            [DataMember(Order = 1)]
            public string PhoneNumber { get; set; }
            [DataMember(Order = 2)]
            public string BrandName { get; set; }
            [DataMember(Order = 3)]
            public string MessageCode { get; set; }
            [DataMember(Order = 4)]
            public string[] Params { get; set; }
            [DataMember(Order = 5)]
            public bool IsUnsigned { get; set; }

        }

        [ServiceContract]
        public interface ISmsProtoService
        {
            [OperationContract]
            Task PushSmsToQueue(PushSMSRequest request, CallContext context = default);

        }
    }
}