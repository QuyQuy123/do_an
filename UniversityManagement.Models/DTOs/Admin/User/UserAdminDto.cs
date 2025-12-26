using System;
using System.Collections.Generic;
using System.ComponentModel;
using UniversityManagement.Common.Extensions;

namespace UniversityManagement.Models.DTOs.Admin.Authorize
{
    public class UserAdminDto
    {
        [SkipProperty]
        public Guid Id { get; set; }
        [DisplayName("Họ Tên")]
        public string FullName { get; set; }
        [DisplayName("Địa chỉ Email")]
        public string Email { get; set; }
        [DisplayName("sđt")]
        public string PhoneNumber { get; set; }
        [DisplayName("Nhóm quyền")]
        public List<string> Roles { get; set; }
        [DisplayName("Người tạo")]
        public string CreatedBy { get; set; }
        [DisplayName("Ngày tạo")]
        public string CreatedDate { get; set; }
        [DisplayName("Người sửa")]
        public string LastUpdatedBy { get; set; }
        [DisplayName("Ngày sửa")]
        public string LastUpdatedDate { get; set; }
        [DisplayName("Active")]
        public bool Active { get; set; }
    }

    public class UserDetailModel
    {
        public string Id { get; set; }
        [DisplayName("Họ Tên")]
        public string FullName { get; set; }
        public string Dob { get; set; }
        public string PhoneNumber { get; set; }
        public string Gender { get; set; }
        [DisplayName("Địa chỉ Email")]
        public string Email { get; set; }
        [DisplayName("Nhóm quyền")]
        public List<string> Roles { get; set; }
        public List<ClassRespModel> ClassList { get; set; }
        public string ParentId { get; set; }
    }
    public class ClassRespModel
    {
        public string ClassName { get; set; }
        public string AcademicYear { get; set; }
        public int ClassId { get; set; }
    }


    public class UsersAdminDetail
    {
        [SkipProperty]
        public Guid Id { get; set; }
        [DisplayName("Họ và Tên")]
        public string FullName { get; set; }
        [DisplayName("Username")]
        public string UserName { get; set; }
        [DisplayName("Đơn vị")]
        public string Company { get; set; }
        [DisplayName("Địa chỉ Email")]
        public string Email { get; set; }
        [SkipProperty]
        public bool Active { get; set; }
    }
}
