using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;

namespace School.Tenant.Service
{
    public interface IPayrollComponentService : IVmService<PayrollComponentLink, PayrollComponentLink, PayrollFilter, Result<PayrollComponentLink>>
    {
    }
}
