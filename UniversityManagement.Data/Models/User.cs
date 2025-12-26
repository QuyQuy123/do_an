using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using UniversityManagement.Common;
using UniversityManagement.Common.Data.Repositories;
using UniversityManagement.Common.Extensions;
using UniversityManagement.Common.Helpers;

namespace UniversityManagement.Data.Models
{
    [DisableAuditing]
    public class User : IdentityUser, IPersistentEntity, ITrackedEntity
    {
        [PersonalData]
        [StringLength(255)]
        public string FullName { get; set; }

        [Required]
        [StringLength(255)]
        public override string UserName { get; set; }

        public bool Active { get; set; }

        [PersonalData]
        //[Required]
        public DateTime DOB { get; set; }

        [Column("Gender")]
        public string GenderString
        {
            get { return Gender.ToString(); }
            private set { Gender = value.ParseEnum<Gender>(); }
        }

        [NotMapped]
        [PersonalData]
        [Required]
        public Gender Gender { get; set; }

        [PersonalData]
        [StringLength(50)] 
        public string IdNumber { get; set; }
        public string Address { get; set; }

        [StringLength(255)]
        public string Company { get; set; }

        public DateTime LastLogin { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
        public DateTime LastUpdatedDate { get; set; }
        [DisableAuditing]
        public string LastUpdatedBy { get; set; }
        public string LastUpdatedByName { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? LastUpdatedPassword { get; set; }
        public string CreatedBy { get; set; }
        public string CreatedByName { get; set; }
        public bool IsCancelled { get; set; }
        public string CancellationReason { get; set; }
        public DateTime? CancelDate { get; set; }
        public string LastLoginIpAddress { get; set; }
        public string ImageAvatarUrl { get; set; }
        public string ImageBannerUrl { get; set; }
        public string MBSession { get; set; }
        public string MBCif { get; set; }
        public int ForgotPasswordCount { get; set; }
        [JsonIgnore]
        public List<RefreshToken> RefreshTokens { get; set; }

        public int UserSetInfo { get; set; }
        public DateTime? DateOfIssue { get; set; }// Ngày cấp
        public string PlaceOfIssue { get; set; } // nơi cấp
        public string AccountList { get; set; } // danh sách tài khoản MB
        public string AccountSelected { get; set; } // tài khoản chọn MB

        public virtual ICollection<IdentityUserClaim<string>> Claims { get; set; }
		public virtual ICollection<UserRole> UserRoles { get; set; }
        public ICollection<Class> ClassesTaught { get; set; } = new List<Class>(); // Nếu là giáo viên
        public ICollection<StudentClass> StudentClasses { get; set; } = new List<StudentClass>(); // Nếu là học sinh
        public string ParentId { get; set; }
        public virtual bool CheckFullInfo()
        {
            if(IdNumber.IsNullOrEmpty() || FullName.IsNullOrEmpty() || Gender == Gender.None || DOB == DateTime.MinValue || Email.IsNullOrEmpty() || PhoneNumber.IsNullOrEmpty())
            {
                return false;
            }
            return true;
        }    

		/// <summary>
		/// Default Contructor Create new User with default none Enum Values
		/// </summary>
		public User()
        {
            Address = string.Empty;
            IdNumber = string.Empty;
            Gender = Gender.None;
            IsCancelled = false;
            CancelDate = null;
            UserSetInfo = 0;
        }
    }
}
