using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityManagement.Data.Models.Base;

namespace UniversityManagement.Data.Models
{
    public class Note : BasePersistentTrackedEntity
    {
        [Key]
        public int Id { get; set; }
        public string StudentId { get; set; }
        public User Student { get; set; }
        public int ClassScheduleId { get; set; }
        public ClassSchedule ClassSchedule { get; set; }
        public bool? IsPresent { get; set; }
        public string NoteText { get; set; }
        public decimal MidtermScore { get; set; } // điểm giữa kì
        public decimal SummaryScore { get; set; } // điểm tổng kết môn học
    }
}
