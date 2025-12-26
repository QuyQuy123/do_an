using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityManagement.Data.Models;

namespace UniversityManagement.Models.Homework
{
    public class HomeworkModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string HomeWorkFile { get; set; } // file bài tập 
        public int ClassScheduleId { get; set; } // mã tiết học trong thời khóa biểu
        public DateTime? Deadline { get; set; }
    }
}
