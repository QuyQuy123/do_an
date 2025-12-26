using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityManagement.Models.Score
{
    public class ScoreModel
    {
        public string StudentId { get; set; }
        public string StudentName { get; set; }
        public string StudentDob { get; set; }
        public string StudentGender { get; set; }
        public bool IsReward { get; set; }
        public bool IsSuddenReward { get; set; }
        public bool IsCompleteCourse { get; set; }
        public bool IsUpClass { get; set; }
        public string GeneralAssessment { get; set; }
        public List<StudentScoreModel> StudentScoreModels { get; set; }
    }
    public class StudentScoreModel
    {
        public int SubjectId { get; set; }
        public string SubjectName { get; set; }
        public decimal ScoreNumber { get; set; }
        public string Level { get; set; }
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

    public class ScoreDetailModel
    {
        public string StudentName { get; set; }
        public string StudentDob { get; set; }
        public decimal MidOneScoreNumber { get; set; }
        public decimal EndOneScoreNumber { get; set; }
        public string EndOneComment { get; set; }
        public decimal MidTwoScoreNumber { get; set; }
        public decimal EndTwoScoreNumber { get; set; }
        public string EndTwoComment { get; set; }
    }

    public class ImportScoreExcelRequest
    {
        public IFormFile File { get; set; }
        public int? ClassId { get; set; }
        public string AcademicYear { get; set; }
        public bool DryRun { get; set; } = false;
        public string ActorUserId { get; set; }
    }


    public class ExcelCellErrorDto
    {
        public string Sheet { get; set; }
        public int Row { get; set; }
        public int Col { get; set; }
        public string Cell { get; set; }
        public string Field { get; set; }
        public string Username { get; set; }
        public string Value { get; set; }
        public string Error { get; set; }
        public string TemplateName { get; set; }
    }
}
