using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using UniversityManagement.Data.Models.Base;

namespace UniversityManagement.Data.Models
{
    public class WeeklyMenu : BasePersistentTrackedEntity
    {
        [Key]
        public Guid Id { get; set; }
        public int WeekNumber { get; set; }
        public string AcademicYear { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Notes { get; set; }

        // Navigation properties
        public virtual ICollection<MenuDish> MenuDishes { get; set; }

        public WeeklyMenu()
        {
            MenuDishes = new HashSet<MenuDish>();
        }
    }
}
