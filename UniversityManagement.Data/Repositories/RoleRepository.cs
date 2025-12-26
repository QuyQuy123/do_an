using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using UniversityManagement.Common.Data.Repositories;
using UniversityManagement.Data.Models;
using UniversityManagement.Data.Repositories.Generic;

namespace UniversityManagement.Data.Repositories
{
    public interface IRoleRepository : IRepository<Role>
    {
        Role InitBasicInfo(Role role);
    }
    public class RoleRepository : GenericPersistentTrackedRepository<Role>, IRoleRepository
    {
        public RoleRepository(DbContext dbContext, IHttpContextAccessor httpContextAccessor) : base(dbContext, httpContextAccessor)
        {
        }

        public Role InitBasicInfo(Role role)
        {
            var newRole = role;
            newRole.CreatedDate = DateTime.Now;
            newRole.LastUpdatedDate = DateTime.Now;
            newRole.LastUpdatedBy = CurrentUser;
            return newRole;
        }
    }
}
