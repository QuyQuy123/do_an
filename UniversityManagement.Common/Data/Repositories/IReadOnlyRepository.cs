using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace UniversityManagement.Common.Data.Repositories
{
    public interface IReadOnlyRepository<T> where T : class
    {
        Task<IQueryable<T>> GetAll(string include = "");
        Task<T> Get(Expression<Func<T, bool>> predicate, string include = "");
        Task<IQueryable<T>> FindBy(Expression<Func<T, bool>> predicate, string include = "");
    }
}
