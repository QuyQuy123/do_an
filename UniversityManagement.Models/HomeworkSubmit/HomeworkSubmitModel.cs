using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityManagement.Data.Models;

namespace UniversityManagement.Models.Homework
{
    public class HomeworkSubmitModel
    {
        public Guid Id { get; set; }
        public string SubmitFile { get; set; }
        public string Note { get; set; }
        public Guid HomeworkId { get; set; }
        public Guid? ReplyFrom { get; set; }
        public string UserId { get; set; }
    }
}
