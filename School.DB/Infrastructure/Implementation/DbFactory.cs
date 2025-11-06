using School.Data.Models;

namespace School.DB.Infrastructure
{
    public class DbFactory<T> : Disposable, IDbFactory<T> where T : class
    {
        T? dbContext;

        public T Init(IAppConfig appConfig)
        {
            return dbContext ??= (T)Activator.CreateInstance(typeof(T), appConfig)!;
        }

        protected override void DisposeCore()
        {
            if (dbContext != null)
            {
                ((dynamic)dbContext).Dispose();
            }
        }
    }
}
