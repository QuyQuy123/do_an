using System.Collections.Generic;

public class Response<T>
{
    public Response()
    {
    }
    public Response(T data, string message = null)
    {
        Succeeded = true;
        Message = message;
        Data = data;
    }
    public Response(string message)
    {
        Succeeded = false;
        Message = message;
    }
    public Response(bool status, string message)
    {
        Succeeded = status;
        Message = message;
    }
    public Response(T data, bool status, string message)
    {
        Succeeded = status;
        Message = message;
        Data = data;
    }
    public bool Succeeded { get; set; }
    public string Message { get; set; }
    public List<string> Errors { get; set; }
    public T Data { get; set; }
}

public class ResponseRedirect
{
    public ResponseRedirect(bool status, string redirect)
    {
        Status = status;
        Redirect = redirect;
    }

    public bool Status { get; set; }
    public string Redirect { get; set; }
}