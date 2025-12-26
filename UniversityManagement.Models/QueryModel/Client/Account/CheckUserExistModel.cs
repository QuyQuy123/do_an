using System;
using UniversityManagement.Common;
using UniversityManagement.Common.Extensions;

namespace UniversityManagement.Models.QueryModel.Client.Account
{
    [FilterValidate]
    public class CheckUserExistModel
	{
        public string Username { get; set; }
        public string IdNumber { get; set; }
    }
}
