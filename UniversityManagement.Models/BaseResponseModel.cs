using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Text.Json.Serialization;
using UniversityManagement.Common.Helpers;

public class BaseResponse
{
    private readonly List<IdentityError> _errors = new List<IdentityError>();
    public bool Succeeded { get; protected set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public string Message { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public int? StatusCode { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public IEnumerable<IdentityError> Errors => _errors.Count == 0 ? null : _errors;
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public object Data { get; protected set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Authen { get; set; }
    public static BaseResponse Success => new BaseResponse { Succeeded = true };
    public static BaseResponse Fail => new BaseResponse { Succeeded = false };

	#region Func
	public static BaseResponse Ok()
    {
        var result = new BaseResponse { Succeeded = true };

        return result;
    }
    
    public static BaseResponse Ok(object value, string msg = "")
    {
        var result = new BaseResponse { Succeeded = true, Message = msg };
        if (value != null)
        {
            result.Data = value;
        }

        return result;
    }
    public static BaseResponse Ok<T>(T response, bool succeeded)
    {
        var result = new BaseResponse { Succeeded = succeeded };
        if (response != null)
        {
            result.Data = response;
        }

        return result;
    }
    public static BaseResponse Ok(string message, bool succeeded)
    {
        var result = new BaseResponse { Succeeded = succeeded, Message = message };
        return result;
    }
    public static BaseResponse Ok(string message, bool succeeded, int statusCode)
    {
        var result = new BaseResponse { Succeeded = succeeded, Message = message, StatusCode = statusCode };
        return result;
    }
    public static BaseResponse Ok<T>(T response, bool succeeded, string message)
    {
        var result = new BaseResponse { Succeeded = succeeded, Message = message };
        if (response != null)
        {
            result.Data = response;
        }

        return result;
    }

    public static BaseResponse Ok(object value, bool succeeded, string message = "")
    {
        var result = new BaseResponse { Succeeded = succeeded, Message = message };
        if (value != null)
        {
            result.Data = value;
        }

        return result;
    }

    public static BaseResponse Authorized(bool isAuthen, bool succeeded)
	{
		var result = new BaseResponse { Succeeded = succeeded , Authen = isAuthen};
		return result;
	}
	public static BaseResponse Failed(params IdentityError[] errors)
    {
        var result = new BaseResponse { Succeeded = false };

        if (errors != null)
        {
            result._errors.AddRange(errors);
        }

        return result;
    }
    public static BaseResponse FailedValue(object value, ErrorMessage error)
    {
        var result = new BaseResponse { Succeeded = false };
        var errors = new List<IdentityError>() { new IdentityError() { Code = error.ToString(), Description = error.GetDisplayName() } };
        result._errors.AddRange(errors);
        if (value != null)
        {
            result.Data = value;
        }
        return result;
    }
    public static BaseResponse FailedMessage(string message)
    {
		var result = new BaseResponse { Succeeded = false, Message = message };
		return result;
	}
    public static BaseResponse Failed(ErrorMessage error)
    {
        var result = new BaseResponse { Succeeded = false };
        var errors = new List<IdentityError>() { new IdentityError() { Code = error.ToString(), Description = error.GetDisplayName() } };
        result._errors.AddRange(errors);
        return result;
    }
    public static BaseResponse Failed(string error)
    {
        var result = new BaseResponse { Succeeded = false };

        var errors = new List<IdentityError>() { new IdentityError() { Description = error } };
        result._errors.AddRange(errors);
        return result;
    }
    public static BaseResponse Failed(int statusCode, params IdentityError[] errors)
    {
        var result = new BaseResponse { StatusCode = statusCode, Succeeded = false };

        if (errors != null)
        {
            result._errors.AddRange(errors);
        }

        return result;
    }

    public static BaseResponse Failed(HttpStatusCode statusCode, ErrorMessage? errorMessage)
    {
        var result = new BaseResponse { Succeeded = false, StatusCode = (int)statusCode };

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

public class BaseResponseError
{
    private readonly List<IdentityError> _errors = new List<IdentityError>();
    public bool Succeeded { get; protected set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public IEnumerable<IdentityError> Errors => _errors.Count == 0 ? null : _errors;
    public static BaseResponseError Push(string code, string description)
    {
        var result = new BaseResponseError { Succeeded = false };
        result._errors.Add(new IdentityError
        {
            Code = code,
            Description = description
        });

        return result;
    }
    public static BaseResponseError Push(Enum code, string description)
    {
        var result = new BaseResponseError { Succeeded = false };
        result._errors.Add(new IdentityError
        {
            Code = code.ToString(),
            Description = description
        });

        return result;
    }
    public static BaseResponseError Push(Enum code, ErrorMessage description)
    {
        var result = new BaseResponseError { Succeeded = false };
        result._errors.Add(new IdentityError
        {
            Code = code.ToString(),
            Description = description.GetDisplayName()
        });

        return result;
    }
    public static BaseResponseError Failed(params IdentityError[] errors)
    {
        var result = new BaseResponseError { Succeeded = false };
        if (errors != null)
        {
            result._errors.AddRange(errors);
        }

        return result;
    }
}










public class BaseResponseNew<T>
{
	private readonly List<IdentityError> _errors = new List<IdentityError>();
	public bool Succeeded { get; protected set; }
	public string Message { get; set; }
	public int? StatusCode { get; set; }
	public IEnumerable<IdentityError> Errors => _errors.Count == 0 ? null : _errors;
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public T? Data { get; protected set; }
	public static BaseResponseNew<T?> True => new BaseResponseNew<T> { Succeeded = true };
	public static BaseResponseNew<T> False => new BaseResponseNew<T> { Succeeded = false };
	public static BaseResponseNew<T> Success(T response)
	{
		var result = new BaseResponseNew<T> { Succeeded = true };
		if (response != null)
		{
			result.Data = response;
		}
		return result;
	}
	public static BaseResponseNew<T> Failed(T response, string message)
	{
		var result = new BaseResponseNew<T> { Succeeded = false, Message = message };
		if (response != null)
		{
			result.Data = response;
		}
		return result;
	}
    public static BaseResponseNew<T> FailedMessage(string message)
	{
		var result = new BaseResponseNew<T> { Succeeded = false, Message = message };
		return result;
	}
	public static BaseResponseNew<T> ErrorMessage(T response, string message)
	{
		var result = new BaseResponseNew<T> { Succeeded = false, Message = message };
		if (response != null)
		{
			result.Data = response;
		}
		return result;
	}
	public static BaseResponseNew<T> SuccessMessage(string message)
	{
		var result = new BaseResponseNew<T> { Succeeded = true, Message = message };
		return result;
	}
	public static BaseResponseNew<T> Ok(T response, bool succeeded, string message)
	{
		var result = new BaseResponseNew<T>
		{
			Succeeded = succeeded,
			Message = message
		};
		if (response != null)
		{
			result.Data = response;
		}

		return result;
	}
}

