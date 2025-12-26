using System.Collections.Generic;
using UniversityManagement.Models.Common;

namespace UniversityManagement.Models.Admin
{
    public class AdminUsersModel : PagingModel
    {
        public List<UserModel> ListUser { get; set; }

        public int TotalCount { get; set; }

        public AdminUsersModel()
        {
            ListUser = new List<UserModel>();
            TotalCount = 0;
        }
    }
}
