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
    public class Payment : BasePersistentTrackedEntity
    {
        [Key]
        public int Id { get; set; }
        public string StudentId { get; set; }
        public User Student { get; set; }
        public decimal TotalFee { get; set; }
        public string AcademicYear { get; set; }
        public string QRPayment { get; set; }
        public string ClassName { get; set; }
        [Required]
        [NotMapped]
        public PaymentType PaymentType { get; set; }
        [Column("PaymentType")]
        public string PaymentTypeString
        {
            get { return PaymentType.ToString(); }
            private set { PaymentType = value.ParseEnum<PaymentType>(); }
        }
        [Required]
        [NotMapped]
        public PaymentStatus PaymentStatus { get; set; }
        [Column("PaymentStatus")]
        public string PaymentStatusString
        {
            get { return PaymentStatus.ToString(); }
            private set { PaymentStatus = value.ParseEnum<PaymentStatus>(); }
        }
    }
}
