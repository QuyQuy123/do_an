using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using UniversityManagement.Common.Extensions;

namespace UniversityManagement.Data.Models
{
    [DisableAuditing]
    public class RefreshToken
    {
        [Key]
        [JsonIgnore]
        public int Id { get; set; }

        public string Token { get; set; }
        public DateTime Expires { get; set; }
        [NotMapped]
        public bool IsExpired { get { return DateTime.Now >= Expires; } }
        public DateTime Created { get; set; }
        public string CreatedByIp { get; set; }
        public DateTime? Revoked { get; set; }
        [NotMapped]
        public bool IsActive { get { return Revoked == null && !IsExpired; } }
        public string UserId { get; set; }
        [ForeignKey("UserId")]
        public User User { get; set; }
    }

}
