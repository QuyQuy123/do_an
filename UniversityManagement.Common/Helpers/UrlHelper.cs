using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Net;
using System.Web;

public static class UrlHelper
{
    
    public static string GetQueryParameter(this string uriString, string paramName)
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
	public static string RemoveDomain(this string url)
	{
		
		// Kiểm tra xem URL có hợp lệ không
		if (Uri.IsWellFormedUriString(url, UriKind.Absolute))
		{
			Uri uri = new Uri(url);

			// Trả về phần đường dẫn và query của URL
			url = uri.PathAndQuery;
		}

		// Nếu URL không hợp lệ, trả về chuỗi ban đầu
		if(url.StartsWith("/"))
			url = url.Substring(1);
		return url;
	}
	public static string RemoveQuery(this string url)
	{
		// Kiểm tra xem chuỗi có phải là URL hợp lệ với domain
		if (Uri.TryCreate(url, UriKind.Absolute, out Uri uriResult))
		{
			// Lấy phần path từ URL (không bao gồm query string)
			return uriResult.AbsolutePath.TrimStart('/');
		}
		// Xử lý trường hợp chỉ có path và query
		else if (Uri.TryCreate(url, UriKind.Relative, out uriResult))
		{
			// Tách phần path từ query string nếu có
			var path = uriResult.OriginalString.Split('?')[0];
			return path.TrimStart('/');
		}

		// Nếu chuỗi không hợp lệ, trả về chuỗi rỗng
		return string.Empty;
	}

	public static string GetQueryValue(this string url, string key)
	{
		Uri uri;
		if (url.StartsWith("/"))
			url = url.Substring(1);
		// Kiểm tra xem URL có chứa domain hay không
		if (Uri.IsWellFormedUriString(url, UriKind.Absolute))
		{
			uri = new Uri(url);
		}
		else
		{
			// Giả sử đường dẫn không có domain là một phần của URL đầy đủ
			uri = new Uri("https://example.com" + url);
		}

		// Lấy query string từ URL và phân tích nó thành các cặp key-value
		var query = HttpUtility.ParseQueryString(uri.Query);
		return query[key];
	}

	public static string UrlDecode(this string encodedString)
	{
		string decodedString = WebUtility.UrlDecode(encodedString);

		return decodedString;
	}
}