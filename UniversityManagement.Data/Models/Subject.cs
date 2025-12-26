using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityManagement.Common;
using UniversityManagement.Common.Helpers;
using UniversityManagement.Data.Models.Base;

namespace UniversityManagement.Data.Models
{
    public class Subject : BasePersistentTrackedEntity
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public bool? IsOnlyLevel { get; set; }
        [Required]
        [NotMapped]
        public SubjectType SubjectType { get; set; }
        [Column("SubjectType")]
        public string SubjectTypeString
        {
            get { return SubjectType.ToString(); }
            private set { SubjectType = value.ParseEnum<SubjectType>(); }
        }
    }
}
