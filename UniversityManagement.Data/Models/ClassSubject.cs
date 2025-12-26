using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityManagement.Data.Models.Base;

namespace UniversityManagement.Data.Models
{
    public class ClassSubject : BasePersistentTrackedEntity
    {

        [Key]
        public int Id { get; set; }
        public int ClassId { get; set; }
        public Class Class { get; set; }
        public int SubjectId { get; set; }
        public Subject Subject { get; set; }
    }
}
