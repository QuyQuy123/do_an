using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityManagement.Common;

namespace UniversityManagement.Models.Feedback
{
    public class FeedbackModel
    {

        public Guid Id { get; set; }
        public FeedbackType FeedbackType { get; set; }
        public string Reason { get; set; }
        public string Reply { get; set; }
        public string UserId { get; set; }
        public FeedbackStatus FeedbackStatus { get; set; }
    }
}
