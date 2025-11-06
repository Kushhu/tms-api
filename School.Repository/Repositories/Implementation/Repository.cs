namespace School.Repository
{
    using Microsoft.Data.SqlClient;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Configuration;
    using School.Data.Constants;
    using School.Data.Filters;
    using School.Data.Helpers;
    using School.Data.Models;
    using School.DB.Infrastructure;
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Linq;
    using System.Linq.Expressions;
    using System.Reflection;
    using System.Threading.Tasks;

    public class Repository<T, C> : IRepository<T, C> where T : class where C : DbContext
    {
        public C DbContext { get; private set; }

        private IUnitOfWork<C> _unitOfWork;
        public IConfiguration? config;

        public Repository(
            IDbFactory<C> dbFactory, 
            IUnitOfWork<C> unitOfWork,
            IAppConfig appConfig)
        {
            DbContext = dbFactory.Init(appConfig);
            _unitOfWork = unitOfWork;
        }

        public virtual async Task<T> GetAsync(long id)
        {
            return (await DbContext.Set<T>().FindAsync(id))!;
        }

        public virtual async Task<T> GetAsync(int id)
        {
            return (await DbContext.Set<T>().FindAsync(id))!;
        }

        public virtual async Task<T> GetAsync(Guid uid)
        {
            PropertyInfo propIsDeleted = typeof(T).GetProperty(Constant.Field.IsDeleted, BindingFlags.Public | BindingFlags.Instance)!;
            if (null != propIsDeleted && propIsDeleted.CanWrite)
            {
                ParameterExpression argParam = Expression.Parameter(typeof(T));
                Expression isDeleted = Expression.Property(argParam, Constant.Field.IsDeleted);
                var val = Expression.Constant(false);
                Expression e1 = Expression.Equal(isDeleted, val);
                Expression combined = Expression.AndAlso(e1, e1);

                PropertyInfo propUid = typeof(T).GetProperty(Constant.Field.Uid, BindingFlags.Public | BindingFlags.Instance)!;
                if (null != propUid && propUid.CanWrite)
                {
                    Expression nameUid = Expression.Property(argParam, Constant.Field.Uid);
                    var valUid = Expression.Constant(uid, typeof(Guid));
                    Expression e2 = Expression.Equal(nameUid, valUid);
                    combined = Expression.AndAlso(combined, e2);
                }

                var where = Expression.Lambda<Func<T, bool>>(combined, argParam);

                return (await Task.FromResult<T>(DbContext.Set<T>().Where(where).FirstOrDefault()!)) ?? Activator.CreateInstance<T>();
            }

            return await Task.FromResult<T>(null!);
        }

        public virtual async Task<IEnumerable<T>> GetAllAsync(long? schoolId = 0)
        {
            PropertyInfo propIsDeleted = typeof(T).GetProperty(Constant.Field.IsDeleted, BindingFlags.Public | BindingFlags.Instance)!;
            if (null != propIsDeleted && propIsDeleted.CanWrite)
            {
                ParameterExpression argParam = Expression.Parameter(typeof(T));
                Expression isDeleted = Expression.Property(argParam, Constant.Field.IsDeleted);
                var val = Expression.Constant(false);
                Expression e1 = Expression.Equal(isDeleted, val);
                Expression combined = Expression.AndAlso(e1, e1);

                var where = Expression.Lambda<Func<T, bool>>(combined, argParam);

                return await Task.FromResult<IEnumerable<T>>(DbContext.Set<T>().Where(where));
            }

            return await Task.FromResult<IEnumerable<T>>(DbContext.Set<T>());
        }

        public virtual async Task<IQueryable<T>> GetAllAsync(Filter filter)
        {
            var skip = (filter.Page - 1) * filter.PageSize;

            PropertyInfo propIsDeleted = typeof(T).GetProperty(Constant.Field.IsDeleted, BindingFlags.Public | BindingFlags.Instance)!;
            if (null != propIsDeleted && propIsDeleted.CanWrite)
            {
                ParameterExpression argParam = Expression.Parameter(typeof(T));
                Expression isDeleted = Expression.Property(argParam, Constant.Field.IsDeleted);
                var value = Expression.Constant(false, typeof(bool));
                Expression e1 = Expression.Equal(isDeleted, value);
                Expression combined = Expression.AndAlso(e1, e1);

                PropertyInfo propName = typeof(T).GetProperty(Constant.Field.Name, BindingFlags.Public | BindingFlags.Instance)!;
                if (null != propName && propName.CanWrite && !string.IsNullOrEmpty(filter.Query)) 
                {
                    Expression name = Expression.Property(argParam, Constant.Field.Name);
                    MethodInfo method = typeof(string).GetMethod("Contains", new[] { typeof(string) })!;
                    var valName = Expression.Constant(filter.Query, typeof(string));
                    Expression e2 = Expression.Call(name, method, valName);
                    combined = Expression.AndAlso(combined, e2);
                }

                var where = Expression.Lambda<Func<T, bool>>(combined, argParam);

                return await Task.FromResult(DbContext.Set<T>().Where(where).Skip(skip).Take(filter.PageSize));
            }

            return await Task.FromResult(DbContext.Set<T>().Skip(skip).Take(filter.PageSize));
        }

        public virtual async Task<T> AddAsync(T entity)
        {
            PropertyInfo propUid = typeof(T).GetProperty(Constant.Field.Uid, BindingFlags.Public | BindingFlags.Instance)!;
            if (null != propUid && propUid.CanWrite)
            { 
                propUid.SetValue(entity, Guid.NewGuid(), null);
            }

            PropertyInfo propCreatedOn = typeof(T).GetProperty(Constant.Field.CreatedOn, BindingFlags.Public | BindingFlags.Instance)!;
            if (null != propCreatedOn && propCreatedOn.CanWrite)
            {
                propCreatedOn.SetValue(entity, Utility.GetCurrentDateTime(), null);
            }

            DbContext.Set<T>().Add(entity);
            await DbContext.SaveChangesAsync();
            return entity;
        }

        public virtual async Task<T> AddWithoutSaveAsync(T entity)
        {
            PropertyInfo propUid = typeof(T).GetProperty(Constant.Field.Uid, BindingFlags.Public | BindingFlags.Instance)!;
            if (null != propUid && propUid.CanWrite)
            {
                propUid.SetValue(entity, Guid.NewGuid(), null);
            }

            PropertyInfo propCreatedOn = typeof(T).GetProperty(Constant.Field.CreatedOn, BindingFlags.Public | BindingFlags.Instance)!;
            if (null != propCreatedOn && propCreatedOn.CanWrite)
            {
                propCreatedOn.SetValue(entity, Utility.GetCurrentDateTime(), null);
            }

            DbContext.Set<T>().Add(entity);
            return await Task.FromResult<T>(entity);
        }

        public virtual async Task<T> UpdateAsync(T updated, long key)
        {
            if (updated == null)
            { 
                return null!;
            }

            T existing = (await DbContext.Set<T>().FindAsync(key))!;
            if (existing != null)
            {
                PropertyInfo propUpdatedOn = typeof(T).GetProperty(Constant.Field.UpdatedOn, BindingFlags.Public | BindingFlags.Instance)!;
                if (null != propUpdatedOn && propUpdatedOn.CanWrite)
                {
                    propUpdatedOn.SetValue(updated, Utility.GetCurrentDateTime(), null);
                }

                DbContext.Entry(existing).CurrentValues.SetValues(updated);
                await DbContext.SaveChangesAsync();
            }

            return existing!;
        }

        public virtual async Task<T> UpdateAsync(T updated, Guid key)
        {
            if (updated == null)
            {
                return null!;
            }

            T existing = (await DbContext.Set<T>().FindAsync(key))!;
            if (existing != null)
            {
                PropertyInfo propUpdatedOn = typeof(T).GetProperty(Constant.Field.UpdatedOn, BindingFlags.Public | BindingFlags.Instance)!;
                if (null != propUpdatedOn && propUpdatedOn.CanWrite)
                {
                    propUpdatedOn.SetValue(updated, Utility.GetCurrentDateTime(), null);
                }

                DbContext.Entry(existing).CurrentValues.SetValues(updated);
                await DbContext.SaveChangesAsync();
            }

            return existing!;
        }

        public virtual async Task<T> UpdateWithoutSaveAsync(T updated, long key)
        {
            if (updated == null)
            {
                return null!;
            }

            T existing = (await DbContext.Set<T>().FindAsync(key))!;
            if (existing != null)
            {
                PropertyInfo propUpdatedOn = typeof(T).GetProperty(Constant.Field.UpdatedOn, BindingFlags.Public | BindingFlags.Instance)!;
                if (null != propUpdatedOn && propUpdatedOn.CanWrite)
                {
                    propUpdatedOn.SetValue(updated, Utility.GetCurrentDateTime(), null);
                }

                DbContext.Entry(existing).CurrentValues.SetValues(updated);
            }

            return existing!;
        }

        public virtual async Task<T> UpdateWithoutSaveAsync(T updated, Guid key)
        {
            if (updated == null)
            {
                return null!;
            }

            T existing = (await DbContext.Set<T>().FindAsync(key))!;
            if (existing != null)
            {
                PropertyInfo propUpdatedOn = typeof(T).GetProperty(Constant.Field.UpdatedOn, BindingFlags.Public | BindingFlags.Instance)!;
                if (null != propUpdatedOn && propUpdatedOn.CanWrite)
                {
                    propUpdatedOn.SetValue(updated, Utility.GetCurrentDateTime(), null);
                }

                DbContext.Entry(existing).CurrentValues.SetValues(updated);
            }

            return existing!;
        }

        public virtual async Task<T> UpdateAsync(T updated, int key)
        {
            if (updated == null)
            {
                return null!;
            }

            T existing = (await DbContext.Set<T>().FindAsync(key))!;
            if (existing != null)
            {
                DbContext.Entry(existing).CurrentValues.SetValues(updated);
                await DbContext.SaveChangesAsync();
            }

            return existing!;
        }

        public virtual async Task<T> UpdateAsync(T updated)
        {
            if (updated == null)
            {
                return null!;
            }

            DbContext.Attach(updated);
            DbContext.Entry(updated).State = EntityState.Modified;
            await DbContext.SaveChangesAsync();

            return updated;
        }

        public virtual async Task<IQueryable<T>> Where(Expression<Func<T, bool>> where)
        {
            return await Task.FromResult(DbContext.Set<T>().Where(where));
        }

        public virtual async Task<IQueryable<T>> Where(Expression<Func<T, bool>> where, int skip, int take)
        {
            return await Task.FromResult(DbContext.Set<T>().Where(where).Skip(skip).Take(take));
        }

        public virtual async Task<long> DeleteAsync(T entity)
        {
            DbContext.Set<T>().Remove(entity);
            return await DbContext.SaveChangesAsync();
        }

        public virtual async Task<bool> DeleteAsync(T entity, Guid id)
        {
            PropertyInfo propDeletedOn = entity.GetType().GetProperty(Constant.Field.DeletedOn, BindingFlags.Public | BindingFlags.Instance)!;
            if (null != propDeletedOn && propDeletedOn.CanWrite)
            {
                propDeletedOn.SetValue(entity, Utility.GetCurrentDateTime(), null);
            }

            PropertyInfo propIsDeleted = entity.GetType().GetProperty(Constant.Field.IsDeleted, BindingFlags.Public | BindingFlags.Instance)!;
            if (null != propIsDeleted && propIsDeleted.CanWrite)
            {
                propIsDeleted.SetValue(entity, Status.Succeeded, null);
                await UpdateAsync(entity, id);
                return true;
            }

            DbContext.Set<T>().Remove(entity);
            await DbContext.SaveChangesAsync();
            return true;
        }

        public virtual async Task<int> DeleteAsync(T entity, int id)
        {
            PropertyInfo propDeletedOn = entity.GetType().GetProperty(Constant.Field.DeletedOn, BindingFlags.Public | BindingFlags.Instance)!;
            if (null != propDeletedOn && propDeletedOn.CanWrite)
            {
                propDeletedOn.SetValue(entity, Utility.GetCurrentDateTime(), null);
            }

            PropertyInfo propIsDeleted = entity.GetType().GetProperty(Constant.Field.IsDeleted, BindingFlags.Public | BindingFlags.Instance)!;
            if (null != propIsDeleted && propIsDeleted.CanWrite)
            {
                propIsDeleted.SetValue(entity, Status.Succeeded, null);
                await UpdateAsync(entity, id);
                return id;
            }

            DbContext.Set<T>().Remove(entity);
            return await DbContext.SaveChangesAsync();
        }

        public virtual async Task<long> DeleteAsync(Expression<Func<T, bool>> where)
        {
            var entities = DbContext.Set<T>().Where(where);
            DbContext.Set<T>().RemoveRange(entities);
            return await DbContext.SaveChangesAsync();
        }

        public virtual IEnumerable<T> ExecuteSP<T>(string query, params SqlParameter[] SqlPrms) where T : new()
        {
            DataSet ds = new DataSet();
            string connectionString = DbContext.Database.GetDbConnection().ConnectionString;            
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddRange(SqlPrms);
                    command.CommandTimeout = 0;
                    conn.Open();
                    command.CommandType = CommandType.StoredProcedure;

                    using (SqlDataAdapter dataAdapter = new SqlDataAdapter(command))
                    {
                        try
                        {
                            dataAdapter.SelectCommand = command;
                            dataAdapter.Fill(ds);
                        }
                        catch (Exception)
                        {

                        }
                        finally
                        {
                            conn.Close();
                        }
                    }
                }
            }

            return Utility.CreateListFromTable<T>(ds.Tables[0]);
        }

        public virtual async Task TruncateAsync(String TableName)
        {
            await DbContext.Database.ExecuteSqlRawAsync("Truncate Table " + TableName);
        }

        public virtual async Task SaveAsync()
        {
            DbContext.SaveChanges();
            await _unitOfWork.CommitAsync();
        }

        public virtual async Task BeginTransaction()
        {
            await _unitOfWork.BeginTransaction();
        }

        public virtual async Task Rollback()
        {
            await _unitOfWork.Rollback();
        }

        public virtual async Task CommitAsync()
        {
            await _unitOfWork.CommitAsync();
        }
    }
}