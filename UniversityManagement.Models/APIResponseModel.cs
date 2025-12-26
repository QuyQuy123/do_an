using System.Collections.Generic;
using System.Text.Json.Serialization;
using UniversityManagement.Common.Helpers;

namespace UniversityManagement.Models
{
    public class APIResponseModel
    {
        [JsonPropertyName("code")]
        public string Code { get; set; }
        [JsonPropertyName("message")]
        public string Message { get; set; }
        [JsonPropertyName("description")]
        public string Description { get; set; }
        [JsonPropertyName("data")]
        public object Data { get; set; }

    }
    public class APICustomerModel
    {
        [JsonPropertyName("msisdn")]
        public string PhoneNumber { get; set; }
        [JsonPropertyName("fullName")]
        public string Name { get; set; }
        [JsonPropertyName("avatar")]
        public string Avatar { get; set; }
        [JsonPropertyName("idCard")]
        public string IdentityCard { get; set; }
        [JsonPropertyName("gender")]
        public string Gender { get; set; }
        [JsonPropertyName("birthday")]
        public string BirthDay { get; set; }
        [JsonPropertyName("fullAddress")]
        public string Address { get; set; }
        [JsonPropertyName("email")]
        public string Email { get; set; }
    }
    public class ResponseResult
    {
        private static readonly ResponseResult _result = new ResponseResult { Existed = true };
        private readonly List<ReponseError> _errors = new List<ReponseError>();

        public bool Existed { get; protected set; }
        public bool Succeeded { get; protected set; }
        public IEnumerable<ReponseError> Errors => _errors;
        public static ResponseResult Exist => _result;
        public static ResponseResult Success => new ResponseResult { Succeeded = true };
        public static ResponseResult NotExist => new ResponseResult { Existed = false };
        #region 
        public static ResponseResult Failed(params ReponseError[] errors)
        {
            var result = new ResponseResult { Succeeded = false };
            if (errors != null)
            {
                result._errors.AddRange(errors);
            }
            return result;
        }
        public static ResponseResult Failed(ErrorMessage error)
        {
            var result = new ResponseResult { Succeeded = false };
            result._errors.Add(new ReponseError() { Code = error.ToString(), Message = error.GetDisplayName() });
            return result;
        }
        #endregion
    }
    public class ReponseError
    {
        public string Code { get; set; }
        public string Message { get; set; }
        public string Description { get; set; }
    }
}
