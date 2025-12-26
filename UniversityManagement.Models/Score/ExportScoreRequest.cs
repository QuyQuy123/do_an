using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityManagement.Models.Score
{
    public class ExportScoreRequest
    {
        public int ClassId { get; set; }
        public string AcademicYear { get; set; } // "2025-2026"
        public int Semester { get; set; } // 1 hoặc 2
        public int? GradeId { get; set; } // Optional: Khối (nếu cần filter)
    }
}
