using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityManagement.Models.Schedule
{
    public class ScheduleResponseViewModel
    {
        public DateTime Date { get; set; }
        public string DayOfWeek { get; set; } // Thứ trong tuần
        public int Period { get; set; }       // Tiết học
        public string SubjectName { get; set; }
        public string ClassName { get; set; }
        public int ScheduleId { get; set; }
        public bool? IsPresent { get; set; }
        public string NoteText { get; set; }
        public string TeacherName { get; set; }
    }
    public class StudentWithParentDto
    {
        public string StudentId { get; set; }
        public string StudentName { get; set; }

        public string ParentId { get; set; }
        public string ParentName { get; set; }
        public string ParentPhoneNumber { get; set; }
    }
    public class ImportScheduleFormModel
    {
        public IFormFile File { get; set; }
        public string startDate { get; set; }
        public string endDate { get; set; }
        public string ClassName { get; set; }
    }
}