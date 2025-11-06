namespace School.DB.Infrastructure
{
    using Microsoft.EntityFrameworkCore.Storage;
    using School.Data.Models;
    using System;
    using System.Threading.Tasks;

    public class UnitOfWork<T> : IUnitOfWork<T> where T : class
    {
        private readonly IDbFactory<T> _dbFactory;
        private readonly IAppConfig _appConfig;
        private T? dbContext;
        private IDbContextTransaction? _transaction;

        public UnitOfWork(IDbFactory<T> dbFactory, IAppConfig appConfig)
        {
            _dbFactory = dbFactory;
            _appConfig = appConfig;
        }

        public dynamic DbContext
        {
            get { return dbContext ??= _dbFactory.Init(_appConfig); }
        }

        public async Task BeginTransaction()
        {
            await Task.Run(() =>
            {
                _transaction = DbContext.Database.BeginTransaction();
            });
        }

        public async Task Rollback()
        {
            await Task.Run(() =>
            {
                if (_transaction != null)
                {
                    _transaction.Rollback();
                    _transaction.Dispose();
                }
            });
        }

        public async Task CommitAsync()
        {
            try
            {
                await DbContext.SaveChangesAsync();
                _transaction?.Commit();
                    
            }
            catch (Exception)
            {
                _transaction?.Rollback();
            }
            finally
            {
                _transaction?.Dispose();
            }
        }
    }
}
