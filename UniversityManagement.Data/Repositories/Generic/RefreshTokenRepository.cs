using Microsoft.EntityFrameworkCore;
using UniversityManagement.Common.Data.Repositories;
using UniversityManagement.Data.Models;
using UniversityManagement.Data.Repositories.Generic;

namespace UniversityManagement.Data.Repositories
{
    public interface IRefreshTokenRepository : IRepository<RefreshToken>
    {
    }
    public class RefreshTokenRepository : GenericRepository<RefreshToken>, IRefreshTokenRepository
    {
        public RefreshTokenRepository(DbContext dbContext) : base(dbContext)
        {
        }
    }
}
