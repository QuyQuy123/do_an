using System.Collections.Generic;
using System.ComponentModel;
using System.Text.Json.Serialization;

namespace UniversityManagement.Common
{
    public class PermissionClaims
    {
        [Description("Khách hàng")]
        public readonly struct CustomerClaims
        {
            [Description("Danh sách")]
            public const string List = "customer.list";
           
        }
        

        [Description("Nhóm quyền")]
        public readonly struct RoleClaims
        {
            [Description("Thêm")]
            public const string Create = "role.create";
            [Description("Sửa")]
            public const string Edit = "role.edit";
            [Description("Chi tiết")]
            public const string Detail = "role.detail";
            [Description("Danh sách")]
            public const string List = "role.list";
            [Description("Kích hoạt")]
            public const string Status = "role.status";
        }
        
        [Description("User")]
        public readonly struct UserClaims
        {
            [Description("Danh sách user")]
            public const string UserManager = "user.manager";
            [Description("Tắt 2FA")]
            public const string UserDisable2FA = "user.disable2fa";
        }
        

        public class ClaimItem
        {
            public string Name { get; set; }
            public string Value { get; set; }
        }

        public sealed class SeedClaims
        {
            public string Name { get; set; }
            public List<ClaimItem> Items { get; set; }
        }
    }

    [Description("Quản lý job")]
    public readonly struct HangfireClaims
    {
        [Description("Quản lý")]
        public const string Index = "active.Hangfire";
    }

    public class SideBarPermissionClaims
    {


        
        [Description("Phân quyền")]
        public readonly struct RoleClaims
        {
            [Description("Danh sách phân quyền")]
            public const string List = "role.list";

            [Description("Danh sách người dùng")]
            public const string UserManager = "user.manager";
        }

        [Description("Khách hàng")]
        public readonly struct CustomerClaims
        {
            public const string List = "customer.list";
        }

        [Description("Hợp đồng")]
        public readonly struct ContractClaims
        {
            public const string List = "contract.list";
        }

    }
}