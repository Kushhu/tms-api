using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;

namespace School.Tenant.Service
{
    public interface ISalaryComponentService : IVmService<SalaryComponents, SalaryComponents, Filter, Result<SalaryComponents>>
    {
    }
}
