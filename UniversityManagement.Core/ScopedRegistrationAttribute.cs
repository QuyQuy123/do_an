using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityManagement.Core
{
    public class ScopedRegistrationAttribute : System.Attribute
    { }
    public class SingletonRegistrationAttribute : System.Attribute 
    { }

    public class TransientRegistrationAttribute : System.Attribute 
    { }
}
