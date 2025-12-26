using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityManagement.Models.LunchNote;

namespace UniversityManagement.Models.LunchRegistration
{
    public class LunchRegistrationModel
    {
        public Guid Id { get; set; }
        public DateTime Date { get; set; } // Ngày ăn
        public string AcademicYear { get; set; }
        public string StudentId { get; set; }
        public string StudentName { get; set; }
        public int Period { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool? IsPresent { get; set; }
        public LunchRegistrationNoteModel LunchRegistrationNote { get; set; }
    }
}
