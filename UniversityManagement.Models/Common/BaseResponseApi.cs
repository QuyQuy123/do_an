using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Text.Json.Serialization;
using UniversityManagement.Common.Helpers;

namespace UniversityManagement.Models.Common
{
    public class BaseResponseApi
    {
        private readonly List<IdentityError> _errors = new List<IdentityError>();
        public bool Succeeded { get; protected set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public string Message { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public int? StatusCode { get; protected set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public IEnumerable<IdentityError> Errors => _errors.Count == 0 ? null : _errors;
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public object Data { get; protected set; }
        public static BaseResponseApi Success => new BaseResponseApi { Succeeded = true };

        #region Func
        public static BaseResponseApi Ok()
        {
            var result = new BaseResponseApi { Succeeded = true };

            return result;
        }
        public static BaseResponseApi Ok(ErrorMessage msg)
        {
            var result = new BaseResponseApi { Succeeded = true, Message = msg.GetDisplayName() };

            return result;
        }
        public static BaseResponseApi Ok(object value, string msg = "")
        {
            var result = new BaseResponseApi { Succeeded = true, Message = msg };
            if (value != null)
            {
                result.Data = value;
            }

            return result;
        }
        public static BaseResponseApi Ok<T>(T response, bool succeeded)
        {
            var result = new BaseResponseApi { Succeeded = succeeded };
            if (response != null)
            {
                result.Data = response;
            }

            return result;
        }
        public static BaseResponseApi Ok<T>(T response, bool succeeded, string message)
        {
            var result = new BaseResponseApi { Succeeded = succeeded, Message = message };
            if (response != null)
            {
                result.Data = response;
            }

            return result;
        }
        public static BaseResponseApi Failed(params IdentityError[] errors)
        {
            var result = new BaseResponseApi { Succeeded = false };

            if (errors != null)
            {
                result._errors.AddRange(errors);
            }

            return result;
        }
        public static BaseResponseApi FailedValue(object value, ErrorMessage error)
        {
            var result = new BaseResponseApi { Succeeded = false };
            var errors = new List<IdentityError>() { new IdentityError() { Code = error.ToString(), Description = error.GetDisplayName() } };
            result._errors.AddRange(errors);
            if (value != null)
            {
                result.Data = value;
            }
            return result;
        }
        public static BaseResponseApi Failed(ErrorMessage error)
        {
            var result = new BaseResponseApi { Succeeded = false };
            var errors = new List<IdentityError>() { new IdentityError() { Code = error.ToString(), Description = error.GetDisplayName() } };
            result._errors.AddRange(errors);
            return result;
        }
        public static BaseResponseApi Failed(string error)
        {
            var result = new BaseResponseApi { Succeeded = false };

            var errors = new List<IdentityError>() { new IdentityError() { Description = error } };
            result._errors.AddRange(errors);
            return result;
        }
        public static BaseResponseApi Failed(int statusCode, params IdentityError[] errors)
        {
            var result = new BaseResponseApi { StatusCode = statusCode, Succeeded = false };

            if (errors != null)
            {
                result._errors.AddRange(errors);
            }

            return result;
        }

        public static BaseResponseApi Failed(HttpStatusCode statusCode, ErrorMessage? errorMessage)
        {
            var result = new BaseResponseApi { Succeeded = false, StatusCode = (int)statusCode };

            if (errorMessage != null)
            {
                result._errors.Add(new IdentityError
                {
                    Code = errorMessage.ToString(),
                    Description = errorMessage.Value.GetDisplayName()
                });
            }

            return result;
        }
        #endregion
        public static (int sum, int count) Tally()
        {
            var res = (sum: 0, count: 0);
            return res;
        }

        #region Private
        [DebuggerDisplay("{Debubgger}")]
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private string Debubgger { get => Succeeded ? nameof(Succeeded) : "Failed"; }
        #endregion
    }

    public class BaseResponseApiError
    {
        private readonly List<IdentityError> _errors = new List<IdentityError>();
        public bool Succeeded { get; protected set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public IEnumerable<IdentityError> Errors => _errors.Count == 0 ? null : _errors;
        public static BaseResponseApiError Push(string code, string description)
        {
            var result = new BaseResponseApiError { Succeeded = false };
            result._errors.Add(new IdentityError
            {
                Code = code,
                Description = description
            });

            return result;
        }
        public static BaseResponseApiError Push(Enum code, string description)
        {
            var result = new BaseResponseApiError { Succeeded = false };
            result._errors.Add(new IdentityError
            {
                Code = code.ToString(),
                Description = description
            });

            return result;
        }
        public static BaseResponseApiError Push(Enum code, ErrorMessage description)
        {
            var result = new BaseResponseApiError { Succeeded = false };
            result._errors.Add(new IdentityError
            {
                Code = code.ToString(),
                Description = description.GetDisplayName()
            });

            return result;
        }
        public static BaseResponseApiError Failed(params IdentityError[] errors)
        {
            var result = new BaseResponseApiError { Succeeded = false };
            if (errors != null)
            {
                result._errors.AddRange(errors);
            }

            return result;
        }
    }

}
