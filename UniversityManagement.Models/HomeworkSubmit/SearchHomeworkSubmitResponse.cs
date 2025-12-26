using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityManagement.Models.HomeworkSubmit
{
    public class SearchHomeworkSubmitResponse
    {
        public Guid Id { get; set; }
        public string SubmitFile { get; set; }
        public string Note { get; set; }
        public Guid HomeworkId { get; set; }
        public Guid? ReplyFrom { get; set; }
        public string UserId { get; set; }
        public DateTime LastUpdatedDate { get; set; }
        public string StudentName { get; set; }
        public string StudentDOB { get; set; }
        public SearchHomeworkSubmitReply ReplyInfo { get; set; }
    }

    public class SearchHomeworkSubmitReply
    {
        public Guid Id { get; set; }
        public string SubmitFile { get; set; }
        public string Note { get; set; }
        public Guid HomeworkId { get; set; }
        public Guid? ReplyFrom { get; set; }
        public string UserId { get; set; }
        public string TeacherName { get; set; }
        public string TeacherDOB { get; set; }
        public string LastUpdatedDate { get; set; }
    }
}
