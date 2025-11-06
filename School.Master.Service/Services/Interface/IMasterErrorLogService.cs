namespace School.Master.Services
{
    public interface IMasterErrorLogService
    {
        Task LogExceptionAsync(Exception ex);
        Task LogMessageAsync(string message);
    }
}
