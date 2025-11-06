using School.Data.Entities;
using School.Data.Helpers;
using School.DB.Context;
using School.Repository;

namespace School.Master.Services
{
    public class MasterErrorLogService : IMasterErrorLogService
    {
        private readonly IRepository<ErrorLog, MasterContext> _erorrLogRepository;

        public MasterErrorLogService(IRepository<ErrorLog, MasterContext> errorLogRepository)
        {
            _erorrLogRepository = errorLogRepository;
        }

        public async Task LogExceptionAsync(Exception ex)
        {
            await _erorrLogRepository.AddAsync(new ErrorLog()
            {
                CreatedTime = Utility.GetCurrentDateTime(),
                InnerException = ex.InnerException?.Message ?? null,
                Message = ex.Message,
                Source = ex.Source,
                StackTrace = ex.StackTrace
            });
        }

        public async Task LogMessageAsync(string message)
        {
            await _erorrLogRepository.AddAsync(new ErrorLog()
            {
                CreatedTime = Utility.GetCurrentDateTime(),
                Message = message
            });
        }
    }
}
