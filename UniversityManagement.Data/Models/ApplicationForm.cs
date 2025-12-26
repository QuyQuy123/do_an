using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityManagement.Common;
using UniversityManagement.Common.Helpers;
using UniversityManagement.Data.Models.Base;

namespace UniversityManagement.Data.Models
{
    public class ApplicationForm : BasePersistentTrackedEntity
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        [Required]
        [NotMapped]
        public ApplicationFormType ApplicationFormType { get; set; }
        [Column("ApplicationFormType")]
        public string ApplicationFormTypeString
        {
            get { return ApplicationFormType.ToString(); }
            private set { ApplicationFormType = value.ParseEnum<ApplicationFormType>(); }
        }
        public string Reason { get; set; }
        public string FileUrl { get; set; }
        public string Reply { get; set; }
        [Required]
        [NotMapped]
        public ApplicationFormStatus ApplicationFormStatus { get; set; }
        [Column("ApplicationFormStatus")]
        public string ApplicationFormString
        {
            get { return ApplicationFormStatus.ToString(); }
            private set { ApplicationFormStatus = value.ParseEnum<ApplicationFormStatus>(); }
        }
        public int? SubjectId { get; set; }
        public Subject Subject { get; set; }
        public int? ClassId { get; set; }
        public Class Class { get; set; }
        public string UserId { get; set; }
        public User User { get; set; }
    }
}
