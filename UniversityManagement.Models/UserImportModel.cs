using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityManagement.Common;

namespace UniversityManagement.Models
{
    public class UserImportModel
    {
        public Guid ProductPackDetailId { get; set; }
        public string ReferralCode { get; set; }
    }

    public class UserImportFormModel
    {
        public string FormData { get; set;}
    }
}
