using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using UniversityManagement.Common;
using UniversityManagement.Common.Helpers;
using UniversityManagement.Data.Models.Base;

namespace UniversityManagement.Data.Models
{
    public class Feedback : BasePersistentTrackedEntity
    {
        public Guid Id { get; set; }

        public string Title { get; set; }
        public string Description { get; set; }

        [Required]
        [NotMapped]
        public FeedbackType FeedbackType { get; set; }

        [Column("FeedbackType")]
        public string FeedbackTypeString
        {
            get { return FeedbackType.ToString(); }
            private set { FeedbackType = value.ParseEnum<FeedbackType>(); }
        }

        public string Reason { get; set; }
        public string Reply { get; set; }

        [Required]
        [NotMapped]
        public FeedbackStatus FeedbackStatus { get; set; }

        [Column("FeedbackStatus")]
        public string FeedbackStatusString
        {
            get { return FeedbackStatus.ToString(); }
            private set { FeedbackStatus = value.ParseEnum<FeedbackStatus>(); }
        }

        public int? SubjectId { get; set; }
        public Subject Subject { get; set; }

        public int? ClassId { get; set; }
        public Class Class { get; set; }

        public string UserId { get; set; }
        public User User { get; set; }
    }
}
