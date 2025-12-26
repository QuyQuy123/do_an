using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityManagement.Data.Models.Base;

namespace UniversityManagement.Data.Models
{
    public class LunchRegistration : BasePersistentTrackedEntity
    {
        public Guid Id { get; set; }
        public DateTime Date { get; set; } // Ngày ăn
        public string AcademicYear { get; set; }
        public string StudentId { get; set; }
        public User Student { get; set; }
        public int ClassId { get; set; }
        public int Period { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}
