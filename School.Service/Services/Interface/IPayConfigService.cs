using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.Data.ViewModels;

namespace School.Tenant.Service
{
    public interface IPayConfigService : IVmService<PayConfig, PayConfigVm, Filter, Result<PayConfig>>
    {
    }
}
