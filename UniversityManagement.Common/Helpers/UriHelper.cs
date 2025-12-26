using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;

public interface IUriHelper
{
    string BaseUri { get; }
    Uri Uri { get; }
    string SoapUrl(string query);
    RedirectToActionResult RedirectUrl(RedirectToActionResult result, string query);
    string GetQueryParameter(string uriString, string paramName);
}
public class UriHelper : IUriHelper
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private HttpContext Current => _httpContextAccessor.HttpContext;
    public UriHelper(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public string BaseUri => Current.Request.Scheme + "://" + Current.Request.Host;
    public Uri Uri => new Uri(Current.Request.Scheme + "://" + Current.Request.Host);
    public string SoapUrl(string query)
    {
        return BaseUri + "/" + query;
    }

    public RedirectToActionResult RedirectUrl(RedirectToActionResult result, string query)
    {
        var path = query.Split("/");
        if(path.Count() > 1)
        {
            result.ControllerName = path[0];
            if (path[1].Contains("?"))
            {
                var actionName = path[1].Split("?"); 
                result.ActionName = actionName[0];
                var paramsUrl = actionName[1].Split("&");
                foreach(var param in paramsUrl)
                {
                    var p = param.Split("=");
                    result.RouteValues[p[0]] = p[1];
                }
                return result;
            }
            else
            {
                result.ActionName = path[1];
                return result;
            }
        }
        else
        {
            if (path[0].Contains("#"))
            {
                var pathUrl = path[0].Split("#");
                result.ControllerName = pathUrl[0];
                result.Fragment = pathUrl[1];
                return result;
            }
            else if (path[0].Contains("?"))
            {
                var pathUrl = path[0].Split("?");
                result.ControllerName = pathUrl[0];
                var paramsUrl = pathUrl[1].Split("&");
                foreach (var param in paramsUrl)
                {
                    var p = param.Split("=");
                    result.RouteValues[p[0]] = p[1];
                }
                return result;
            }
            result.ControllerName = path[0];
            return result;
        }
    }
    public string GetQueryParameter(string uriString, string paramName)
    {
        Uri uri;
        bool uriParse = Uri.TryCreate(uriString, UriKind.Absolute, out uri);
        if(!uriParse)
            return null;

        string query = uri.Query;
        if (query.StartsWith("?"))
        {
            query = query.Substring(1);
        }

        string[] queryParams = query.Split('&');
        foreach (string param in queryParams)
        {
            string[] parts = param.Split('=');
            if (parts.Length == 2 && parts[0] == paramName)
            {
                return parts[1];
            }
        }
        return null;
    }
}