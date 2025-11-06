using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;

namespace School.Tenant.Service
{
    public interface ISalaryService : IVmService<Salary, Salary, Filter, Result<Salary>>
    {
    }
}
