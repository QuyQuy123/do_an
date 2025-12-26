using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace UniversityManagement.Common.Helpers
{
    public class AttributeHelper
    {
        [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
        public class ValidateSQLInjectionValueAttribute : ValidationAttribute
        {
            public override bool IsValid(object value)
            {
                var invalidChars = new List<string>() { " or ", "select", "SELSELECTECT", "delay", "--", "/*", "*/", "drop", "from", "true", "false", "delete", "insert", "declare", "exec", ".exe", "where" };
                foreach (var prop in value.GetType().GetProperties())
                {
                    if (prop.Name.ToLower() == "check_sum" || prop.Name.ToLower() == "checksum" || prop.Name.ToLower() == "jsonattribute" || prop.Name.ToLower() == "jsonattributedisplay")
                        continue;
                    if (prop.PropertyType != typeof(string)) continue;
                    else
                    {
                        var valueData = prop.GetValue(value, null);
                        var valueDataString = valueData != null ? valueData.ToString() : "";
                        //if (valueData != null && (prop.Name.ToLower() != "url" && prop.Name.ToLower() != "jsonattribute" && prop.Name.ToLower() != "jsonattributedisplay" && valueData.ToString().Length > 36))
                        //    return false;
                        //else 
                        if (valueData != null)
                        {
                            foreach (var item in invalidChars)
                            {
                                if (valueDataString.IndexOf(item) != -1)
                                    return false;
                                continue;
                            }
                        }
                        continue;
                    }
                }
                return true;
            }
        }
    }
}
