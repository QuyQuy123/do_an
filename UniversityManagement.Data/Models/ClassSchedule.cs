using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityManagement.Data.Models.Base;

namespace UniversityManagement.Data.Models
{
    public class ClassSchedule : BasePersistentTrackedEntity
    {
        [Key]
        public int Id { get; set; }
        public int ClassId { get; set; }
        public Class Class { get; set; }

        public string TeacherId { get; set; }
        public User Teacher { get; set; }
        public int SubjectId { get; set; }
        public Subject Subject { get; set; }
        public DateTime Date { get; set; } // Ngày học
        public int Period { get; set; }    // Tiết học (1–8)
        public string AcademicYear { get; set; } // "2025–2026"
    }
}
