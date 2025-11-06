namespace School.Tenant.Service
{
    public interface IErrorLogService
    {
        Task LogExceptionAsync(Exception ex);
        Task LogMessageAsync(string message);
    }
}
