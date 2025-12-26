using Hangfire.Dashboard;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Linq;
using System.Threading.Tasks;
using UniversityManagement.Common;
using UniversityManagement.Services.Services;

namespace UniversityManagement.Core.Attribute
{
	public class Authorization : AuthorizeAttribute, IAsyncAuthorizationFilter
	{
		private readonly string _claimValue;

		public Authorization(string claimValue)
		{
			_claimValue = claimValue;
		}
		public Authorization(string[] claimValues)
		{
			_claimValue = string.Join(",", claimValues);
		}

		public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
		{
			try
			{
				var _userService = (IUserService)context.HttpContext.RequestServices.GetService(typeof(IUserService));
				var user = await _userService.GetCurrentUser();
				var environment = System.Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
				if (environment == "Production" && !user.TwoFactorEnabled)
					context.Result = new ForbidResult();
				if (!await _userService.IsInClaimAuthAsync(_claimValue, context.HttpContext.User.Identity.Name))
					context.Result = new ForbidResult();
			}
			catch (Exception ex)
			{
				context.HttpContext.Response.StatusCode = 500;
				context.Result = new ObjectResult(new { status = false, message = "InternalServerError" });
			}
		}
	}


}
