using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Http;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace UniversityManagement.Common.Helpers
{
    public static class CookieHelper
    {
        public static void SetCookie(this HttpContext httpContext, string key, string value, int? expireTimeInMinutes = null)
        {
            var cookieOptions = new CookieOptions
            {
                // Tuổi thọ của cookie (thời gian hết hạn)
                Expires = expireTimeInMinutes.HasValue ? DateTime.UtcNow.AddMinutes(expireTimeInMinutes.Value) : DateTime.UtcNow.AddDays(7),
                // Có hiệu lực cho mọi yêu cầu (tức là không bị hủy khi trình duyệt đóng)
                IsEssential = true,
                // Có hiệu lực qua HTTPS (mặc định là true)
                Secure = true,
                // Chỉ cho phép truy cập cookie thông qua HTTP (không cho JavaScript truy cập, mặc định là SameSiteMode.Lax)
                SameSite = SameSiteMode.None,
                HttpOnly = true
            };

            // Đặt cookie vào Response
            httpContext.Response.Cookies.Append(key, value, cookieOptions);
        }
        public static string GetCookie(this HttpContext httpContext, string key)
        {
            var cookie = httpContext.Request.Cookies[key];
            return cookie;
        }
        public static void RemoveCookie(this HttpContext httpContext, string key)
        {
            httpContext.Response.Cookies.Delete(key);
        }

        public static string GenerateDeviceCookie(string userId, string userName, string ipAdress)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes("f3xtmr2ysdrxk8LO2Z3pTeW3FhBmc6la");

            string secretKey = "ntBne}Eu2NEUv?ZhO)[L?-u<qFOb7}";
            string guidString = userId;
            string hashedString = EncryptionHelper.CalculateMD5Hash(secretKey + guidString + ipAdress);
            string hashedSubstring = hashedString.Substring(0, 7);


            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[] {
                new Claim(ClaimTypes.Name, userName),
            }),
                Expires = DateTime.MaxValue,
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
                Claims = new Dictionary<string, object>
                {
                    { "session", hashedSubstring}
                }
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}

