using System.Runtime.Serialization;

namespace UniversityManagement.Infrastructure.Models
{
    [DataContract]
    public class ApiResponseMessage<T>
    {
        [DataMember(Name = "response_code")]
        public string ResponseCode { get; set; }

        [DataMember(Name = "response_message")]
        public string ResponseMessage { get; set; }

        [DataMember(Name = "Data")]
        public T Data { get; set; }
    }
}
