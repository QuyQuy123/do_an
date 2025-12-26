using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityManagement.Data.Models
{
    public class Period
    {
        public int PeriodNumber { get; set; } // 1–8
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
    }
}
