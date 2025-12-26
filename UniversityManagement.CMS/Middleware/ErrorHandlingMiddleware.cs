using Newtonsoft.Json;
using System.Net;

namespace UniversityManagement.Middleware
{
    public class ErrorHandlingMiddleware
    {
        private readonly RequestDelegate next;

        public ErrorHandlingMiddleware(RequestDelegate next)
        {
            this.next = next;
        }

        public async Task Invoke(HttpContext context /* other dependencies */)
        {
            try
            {
                await next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            var code = HttpStatusCode.InternalServerError; // 500 if unexpected
            var message = "Unexpected error";
            /* Todo
            if (exception is NotFoundException)
            {
                code = HttpStatusCode.NotFound;
                message = exception.Message;
            }
            else if (exception is AuthenticationException) {
                code = HttpStatusCode.Unauthorized;
                message = exception.Message;
            }
            else if (exception is AuthorizationException)
            {
                code = HttpStatusCode.BadRequest;
                message = exception.Message;
            }
            else if (exception is DuplicateRecordException)
            {
                code = HttpStatusCode.Conflict;
                message = exception.Message;
            }
            else if (exception is ArgumentNullException)
            {
                code = HttpStatusCode.BadRequest;
                message = exception.Message;
            }
            */
            var result = JsonConvert.SerializeObject(new { error = message });
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)code;
            return context.Response.WriteAsync(result);
        }
    }
}
