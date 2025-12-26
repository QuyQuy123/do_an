using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityManagement.Common;
using UniversityManagement.Data.Models;

namespace UniversityManagement.Models.ApplicationForm
{
    public class ApplicationFormModel
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }

        public ApplicationFormType ApplicationFormType { get; set; }

        public string Reason { get; set; }
        public string Reply { get; set; }
        public string FileUrl { get; set; }

        public ApplicationFormStatus ApplicationFormStatus { get; set; }
        public int? SubjectId { get; set; }
        public int? ClassId { get; set; }
        public string UserId { get; set; }
    }
}
