using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityManagement.Data.Models.Base;

namespace UniversityManagement.Data.Models
{
    public class Grade : BasePersistentTrackedEntity
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
    }
}
