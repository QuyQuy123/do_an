using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using static UniversityManagement.Common.Constants;
using System.Linq;
using System.Threading.Tasks;
using System;
using Microsoft.AspNetCore.Http;
using UniversityManagement.Business.Common;

namespace UniversityManagement.Core.Attribute
{
	public class AuthorizeRolesAttribute : AuthorizeAttribute, IAsyncAuthorizationFilter
	{
		private readonly string[] _roles;
		public AuthorizeRolesAttribute(params string[] roles) : base()
		{
			_roles = roles;
		}

		public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
		{
			//if (context != null && context.HttpContext?.User != null)
			//{
			//	if (_roles.Contains(RoleName.Customer))
			//		return;
			//	else
			//	{
			//		var _userService = context.HttpContext.RequestServices.GetService<IUserManager>();
			//		var user = await _userService.GetUserByName(context.HttpContext.User.Identity.Name);
			//		var securityStamp = context.HttpContext.User.Claims.FirstOrDefault(x => x.Type == "AspNet.Identity.SecurityStamp")?.Value ?? "";
			//		if (user.SecurityStamp != securityStamp)
			//		{
			//			_userService.LogoutUser();
			//			context.Result = new RedirectToActionResult("Login", "Admin", new { });
			//		}
			//		return;
			//	}
			//}
			if (context != null && context.HttpContext?.User != null && !_roles.Contains(RoleName.Parent))
			{

				var _userService = context.HttpContext.RequestServices.GetService<IUserManager>();
				var user = await _userService.GetUserByName(context.HttpContext.User.Identity.Name);
				var httpContext = context.HttpContext;
				var allowAnonymousPresent = httpContext.GetEndpoint()?.Metadata.GetMetadata<Microsoft.AspNetCore.Authorization.AllowAnonymousAttribute>() != null;
				if (allowAnonymousPresent)
					return;
				var securityStamp = context.HttpContext.User.Claims.FirstOrDefault(x => x.Type == "AspNet.Identity.SecurityStamp")?.Value ?? "";
				if (user.SecurityStamp != securityStamp && context.RouteData.Values["action"].ToString().ToLower() != "enableauthenticator")
				{
					context.Result = new RedirectToActionResult("Login", "Admin", new { });
				}
				var environment = System.Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
				Console.WriteLine(environment);
				if (environment == "Production" && !user.TwoFactorEnabled && context.RouteData.Values["action"].ToString().ToLower() != "enableauthenticator")
				{
					context.Result = new RedirectToActionResult("EnableAuthenticator", "Admin", new { });
				}
			}
		}
	}
}
