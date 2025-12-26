using System;

namespace UniversityManagement.Models
{
    public class ExceptionLoggerModel
    {
        public ExceptionLoggerModel(string errorMessage, Exception exception, object model)
        {
            Exception = exception;
            Model = model;
            ErrorMessage = errorMessage;
        }

        public ExceptionLoggerModel(string errorMessage, Exception exception)
        {
            Exception = exception;
            ErrorMessage = errorMessage;
        }

        public ExceptionLoggerModel(string errorMessage, object model)
        {
            Model = model;
            ErrorMessage = errorMessage;
        }
        public string ErrorMessage { get; set; }
        public Exception Exception { get; set; }
        public object Model { get; set; }


    }
}
