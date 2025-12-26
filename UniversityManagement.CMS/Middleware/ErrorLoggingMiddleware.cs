using Serilog;

namespace UniversityManagement.Middleware
{
    public class ErrorLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly Serilog.ILogger logger = Log.ForContext<ErrorLoggingMiddleware>();

        public ErrorLoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception e)
            {
                logger.Error(e, ToString());

                throw;
            }
        }
    }
}
