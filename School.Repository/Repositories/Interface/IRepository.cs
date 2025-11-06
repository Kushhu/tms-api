namespace School.Repository
{
    using Microsoft.Data.SqlClient;
    using Microsoft.EntityFrameworkCore;
    using School.Data.Filters;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Linq.Expressions;
    using System.Threading.Tasks;

    public interface IRepository<T, C> where T : class where C : DbContext
    {
        C DbContext { get; }
        Task<T> GetAsync(long id);
        Task<T> GetAsync(int id);
        Task<T> GetAsync(Guid uid);
        Task<IEnumerable<T>> GetAllAsync(long? schoolId = 0);
        Task<IQueryable<T>> GetAllAsync(Filter filter);
        Task<T> AddAsync(T entity);
        Task<T> AddWithoutSaveAsync(T entity);
        Task<T> UpdateAsync(T entity, long key);
        Task<T> UpdateAsync(T entity, int key);
        Task<T> UpdateAsync(T entity, Guid key);
        Task<T> UpdateWithoutSaveAsync(T updated, long key);
        Task<T> UpdateWithoutSaveAsync(T updated, Guid key);
        Task<T> UpdateAsync(T updated);
        Task<IQueryable<T>> Where(Expression<Func<T, bool>> where);
        Task<IQueryable<T>> Where(Expression<Func<T, bool>> where, int skip, int take);
        Task<long> DeleteAsync(T entity);
        Task<bool> DeleteAsync(T entity, Guid id);
        Task<int> DeleteAsync(T entity, int id);
        Task<long> DeleteAsync(Expression<Func<T, bool>> where);
        IEnumerable<T> ExecuteSP<T>(string query, params SqlParameter[] SqlPrms) where T : new();
        Task TruncateAsync(String TableName);
        Task SaveAsync();
        Task BeginTransaction();
        Task Rollback();
        Task CommitAsync();
    }
}