using Microsoft.EntityFrameworkCore;
using UniversityManagement.Common.Data.Repositories;
using UniversityManagement.Data.Models;
using UniversityManagement.Data.Repositories.Generic;

namespace UniversityManagement.Data.Repositories
{
    public interface ISysAdminRepository : IRepository<SysAdmin>
    {
    }

    public class SysAdminRepository : GenericRepository<SysAdmin>, ISysAdminRepository
    {
        public SysAdminRepository(DbContext dbContext, Microsoft.AspNetCore.Http.IHttpContextAccessor _httpContextAccessor) : base(dbContext)
        {
        }
    }
}
