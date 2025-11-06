namespace School.DB.Infrastructure
{
    public interface IUnitOfWork<T> where T : class
    {
        Task CommitAsync();
        Task BeginTransaction();
        Task Rollback();
    }
}
