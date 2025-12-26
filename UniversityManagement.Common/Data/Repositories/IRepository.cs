using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace UniversityManagement.Common.Data.Repositories
{
    public interface IRepository<T> : IReadOnlyRepository<T> where T : class
    {
        Task<T> Add(T entity);
        Task Delete(T entity);
        Task Update(T entity);
        Task BulkInsert(IList<T> items);
        Task BulkDelete(IList<T> items);
        Task<int> BulkDelete(IQueryable<T> items);
        Task BulkUpdate(IList<T> items);
        Task BulkUpdate(IQueryable<T> items, Expression<Func<T, T>> value);
    }
}
