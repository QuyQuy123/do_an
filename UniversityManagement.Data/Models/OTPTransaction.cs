using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using UniversityManagement.Common;
using UniversityManagement.Common.Helpers;
using UniversityManagement.Data.Models.Base;

namespace UniversityManagement.Data.Models
{
    public class OTPTransaction : BasePersistentTrackedEntity
    {
        [Key]
        public Guid Id { get; set; }
        public string PhoneNumber { get; set; }
        public string OTPCode { get; set; }
        public string ErrorCode { get; set; }
        public string ErrorDesc { get; set; }
        public string ResMessages { get; set; }
        public string ClientTrace { get; set; }
        public DateTime ExpiredDate { get; set; }
        public DateTime EffectiveDate { get; set; }
        //public DateTime CreatedDate { get; set; }

        [Required]
        [NotMapped]
        public OTPType Type { get; set; }

        [Column("Type")]
        public string TypeString
        {
            get { return Type.ToString(); }
            private set { Type = value.ParseEnum<OTPType>(); }
        }

        public int OTPCheckCount { get; set; }
        public bool IsUsed { get; set; }
    }
}
