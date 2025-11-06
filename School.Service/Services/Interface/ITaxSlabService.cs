using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;

namespace School.Tenant.Service
{
    public interface ITaxSlabService : IVmService<TaxSlabs, TaxSlabs, Filter, Result<TaxSlabs>>
    {
    }
}
