using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;

namespace School.Tenant.Service
{
    public interface ISubjectService : IVmService<Subject, Subject, Filter, Result<Subject>>
    {
    }
}
