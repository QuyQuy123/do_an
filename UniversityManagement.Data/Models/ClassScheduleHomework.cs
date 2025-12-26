using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityManagement.Data.Models
{
    public class ClassScheduleHomework
    {
        [Key]
        public int Id { get; set; }
        public int ClassScheduleId { get; set; }
        public ClassSchedule ClassSchedule { get; set; }
        public int HomeworkId { get; set; }
        public Homework Homework { get; set; }

    }
}
