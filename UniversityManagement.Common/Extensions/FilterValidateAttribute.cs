using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text.RegularExpressions;
using UniversityManagement.Common.Helpers;

namespace UniversityManagement.Common.Extensions
{
    public class FilterValidate : ValidationAttribute
    {
        public FilterValidate()
        {
        }
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            
            return ValidationResult.Success;
        }
    }
}
