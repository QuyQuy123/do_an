using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using UniversityManagement.Common;
using UniversityManagement.Data.Models.Base;
using UniversityManagement.Common.Helpers;

namespace UniversityManagement.Data.Models
{
    public class Score : BasePersistentTrackedEntity
    {
        [Key]
        public int Id { get; set; }
        public int SubjectId { get; set; }
        public Subject Subject { get; set; }
        public string StudentId { get; set; }
        public User Student { get; set; }
        public int ClassId { get; set; }
        public Class Class { get; set; }
        public decimal ScoreNumber { get; set; }
        [Required]
        [NotMapped]
        public Level Level { get; set; }
        [Column("Level")]
        public string LevelString
        {
            get { return Level.ToString(); }
            private set { Level = value.ParseEnum<Level>(); }
        }
        public string LevelNote { get; set; }
        public string AcademicYear { get; set; } // "2025–2026"
        public decimal MidOneScoreNumber { get; set; }
        public string MidOneLevel { get; set; }
        public decimal EndOneScoreNumber { get; set; }
        public string EndOneLevel { get; set; }
        public string EndOneComment { get; set; }
        public decimal MidTwoScoreNumber { get; set; }
        public string MidTwoLevel { get; set; }
        public decimal EndTwoScoreNumber { get; set; }
        public string EndTwoLevel { get; set; }
        public string EndTwoComment { get; set; }
    }
}
