using System;
using UniversityManagement.Common;
using UniversityManagement.Data.Models;

namespace UniversityManagement.Models
{
    public interface ISysAdminModel
    {
        Guid Id { get; set; }
        string UserId { get; set; }
        bool Active { get; set; }
        SysAdminType Type { get; set; }
        Guid? ProductProviderId { get; set; }
        User User { get; set; }
    }
    public class SysAdminModel : ISysAdminModel
    {
        public Guid Id { get; set; }
        public string UserId { get; set; }
        public bool Active { get; set; }
        public SysAdminType Type { get; set; }
        public Guid? ProductProviderId { get; set; }
        public User User { get; set; }
    }
}
