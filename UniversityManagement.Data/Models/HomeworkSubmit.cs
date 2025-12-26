using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityManagement.Data.Models.Base;

namespace UniversityManagement.Data.Models
{
    public class HomeworkSubmit : BasePersistentTrackedEntity
    {
        public Guid Id { get; set; }
        public string SubmitFile { get; set; }
        public string Note { get; set; }
        public Guid? ReplyFrom { get; set; }
        public Guid HomeworkId { get; set; }
        public Homework Homework { get; set; }
        public string UserId { get; set; } // người gửi bài tập (lưu id học sinh)
        public User User { get; set; }
    }
}
