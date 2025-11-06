using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;

namespace School.Tenant.Service
{
    public interface IEducationYearService : IVmService<EducationYear, EducationYear, Filter, Result<EducationYear>>
    {
    }
}
