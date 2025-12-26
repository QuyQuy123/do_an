using System;

namespace UniversityManagement.Services.Helper
{
    public class ServiceException : ApplicationException
    {
        public ServiceException() { }
        public ServiceException(string message) : base(message)
        {
        }
        public ServiceException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }

    public class NotFoundException : ServiceException
    {
        public NotFoundException()
        {

        }
        public NotFoundException(string message) : base(message)
        {

        }
    }

    public class InvalidParameterException : ServiceException
    {
        public InvalidParameterException()
        {

        }
        public InvalidParameterException(string message) : base(message)
        {

        }
        public InvalidParameterException(Exception ex) : base(ex.Message, ex.InnerException)
        {

        }
    }

    public class ResultException : ServiceException
    {
        public ResultException()
        {

        }
        public ResultException(string message) : base(message)
        {

        }
        public ResultException(Exception ex) : base(ex.Message, ex.InnerException)
        {

        }
    }

    public class DuplicateRecordException : ServiceException
    {
        /// <summary>
        /// Provide the key which is duplicate
        /// </summary>
        /// <param name="duplicateField"></param>
        public DuplicateRecordException(string duplicateField) : base("Duplicate record found: " + duplicateField)
        {

        }
        /// <summary>
        /// Default duplicate record
        /// </summary>
        public DuplicateRecordException() : base("Duplicate record found")
        {

        }
    }
}
