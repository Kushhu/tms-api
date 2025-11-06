using School.Data.Filters;
using School.Data.Results;
using School.Data.ViewModels;

namespace School.Tenant.Service
{
    public interface ISchoolService : IVmService<Data.Entities.School, SchoolVm, Filter, SchoolResult>
    {
    }
}
