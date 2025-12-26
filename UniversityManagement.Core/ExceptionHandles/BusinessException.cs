using Microsoft.IdentityModel.Tokens;
using System;
using Serilog;

namespace UniversityManagement.Core.ExceptionHandles
{
    [Serializable]
    public class BusinessException : Exception
    {
        public string? Code { get; set; }
        public string? Details { get; set; }
        public string? Description { get; set; }

        private ILogger _logger = Log.ForContext<BusinessException>();

        //public BusinessException()
        //{
        //    LogLevel = LogLevel.Warning;
        //} 

        //public BusinessException(string? message, Exception? innerException)
        //{
        //    LogLevel = LogLevel.Error;
        //    Description = message;

        //}

        public void WriteLog(ILogger logger)
        {
            if (Details.IsNullOrEmpty())
            {
                return;
            }

            logger.Error($"App Exception: {Details} - {Description}");
        }
    }
}
