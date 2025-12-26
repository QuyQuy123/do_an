using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityManagement.Core.Extensions
{
    public class ServerHeaderMiddleware
    {
        private readonly RequestDelegate _next;

        public ServerHeaderMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            context.Response.OnStarting(state =>
            {
                var httpContext = (HttpContext)state;
                httpContext.Response.Headers.Remove("Server");
                httpContext.Response.Headers.Add("Server", "CustomServer");

                httpContext.Response.Headers.Remove("X-Powered-By");
                httpContext.Response.Headers.Add("X-Powered-By", "Developer");
                return Task.FromResult(0);
            }, context);

            await _next(context);
        }
    }
}
