using School.Data.Entities;
using School.Data.Filters;
using School.Data.Responses;
using School.Data.Results;
using School.Data.ViewModels;

namespace School.Tenant.Service
{
    public interface IEmployeeService : IVmService<Employee, Employee, Filter, Result<Employee>>
    {
        public IQueryable<Employee> WhereContains(IQueryable<Employee> query, string k);
        public Task<Response<Result<Employee>>> GetBySchoolId(UserFilter filter);
        public Task<Response> GetEmployeeIdCardDetails(Guid employeeId);
        public Task<Response<List<Employee>>> ProcessExcelFileAsync(List<EmployeeExcelInputVm> data);

    }
}
