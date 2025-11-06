using School.Data.Models;

namespace School.DB.Infrastructure
{
    public interface IDbFactory<T> : IDisposable where T : class
    {
        T Init(IAppConfig appConfig);
    }
}
