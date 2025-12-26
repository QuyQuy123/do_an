using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using UniversityManagement.Common;
using UniversityManagement.Common.Helpers;
using UniversityManagement.Data.Models.Base;

namespace UniversityManagement.Data.Models
{
    public class Customer : BasePersistentTrackedEntity
    {
        [Key]
        public Guid Id { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CustomerCode { get; set; }

        [Required]

        public string UserId { get; set; }
        public string Source { get; set; }

        [NotMapped]
        public string SubscriptionType { get; set; }


        [ForeignKey("UserId")]
        public User User { get; set; }

    }
}
