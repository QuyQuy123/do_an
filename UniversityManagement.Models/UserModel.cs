using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using UniversityManagement.Common;
using UniversityManagement.Data.Models;
using UniversityManagement.Models.DTOs.Admin.Authorize;

namespace UniversityManagement.Models
{
    public class UserModel : User
    {
        public SysAdminType UserType { get; set; }
        public Guid? ProductProviderId { get; set; }
        public List<string> Roles { get; set; }
        public string Role { get; set; }
        public List<string> Claims { get; set; }
        public string PhoneCode { get; set; }
        public string Phone { get; set; }
        public string BirthDay { get; set; }
        public string AvatarPath { get; set; }
        public string FullName { get; set; }
        public string SubscriptionTypeString { get; set; }
        public string CustomerId { get; set; }
    }

    public class UserModelUpdate
    {
        public string UserId { get; set; }
        public string DOB { get; set; }
        public string FullName { get; set; }
        public Gender Gender { get; set; }
        public string PhoneNumber { get; set; }
        public string Role { get; set; }
        public string ParentId { get; set; }
        public string AvatarUrl { get; set; }

        public List<ClassRespModel> ClassList { get; set; }
    }



    public class UserModelGetByParent
    {
        public string StudentId { get; set; }
        public string StudentName { get; set; }
        public string ClassName { get; set; }
        public string GradeName { get; set; }
    }
    public class UserModelGetByClass
    {
        public string StudentId { get; set; }
        public string StudentName { get; set; }
        public string ParentName { get; set; }
        public string ParentId { get; set; }
        public string ParentPhoneNumber { get; set; }
    }
    public class ImportUsersExcelRequest
    {
        public IFormFile File { get; set; }
        public string DefaultPassword { get; set; } = "Admin@12345";
        public bool DryRun { get; set; } = false;
    }


    public class StudentYearEndReportDto
    {
        public string Year { get; set; } = "";
        public string ClassName { get; set; } = "";
        public string GradeName { get; set; } = "";

        public string StudentId { get; set; } = "";
        public string StudentName { get; set; } = "";
        public string? Dob { get; set; }
        public string? Gender { get; set; }

        public List<SubjectRowDto> Subjects { get; set; } = new();
        public List<EvalRowDto> GeneralCompetencies { get; set; } = new();  // Năng lực chung
        public List<EvalRowDto> SpecialCompetencies { get; set; } = new();  // Năng lực đặc thù
        public List<EvalRowDto> Virtues { get; set; } = new();              // Phẩm chất
    }

    public class SubjectRowDto
    {
        public string SubjectName { get; set; } = "";
        public string? Level { get; set; }          // T/H/C
        public decimal? Score { get; set; }         // KTĐK
        public string? Comment1 { get; set; }
        public string? Comment2 { get; set; }
        public string? Note { get; set; }
    }

    public class EvalRowDto
    {
        public string Name { get; set; } = "";
        public string? Level { get; set; }          // T/H/C
        public string? Comment { get; set; }
    }

}
