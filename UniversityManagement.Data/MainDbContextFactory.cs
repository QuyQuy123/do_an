using Microsoft.EntityFrameworkCore;
using UniversityManagement.Data.Repositories;

namespace UniversityManagement.Data
{
    public interface IMainDbContextFactory : Common.Data.IDbContextFactory<MainDbContext>
    {
    }
    public class MainDbContextFactory : Common.Data.IDbContextFactory<MainDbContext>
    {
        private readonly DbContextOptions<MainDbContext> _options;
        private MainDbContext _context;
		public MainDbContextFactory(DbContextOptions<MainDbContext> options)
        {
            _options = options;

		}
        public MainDbContext GetContext()
        {
            if (_context == null)
            {
                _context = new MainDbContext(_options);
            }
            return _context;
        }
    }
}
