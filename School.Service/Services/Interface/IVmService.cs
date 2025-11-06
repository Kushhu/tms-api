using School.Data.Entities;
using School.DB.Context;

namespace School.Tenant.Service
{
    public interface IVmService<T, Tvm, Tfilter, TResult> : IService<T, TenantContext> where T : class where Tvm : class where Tfilter : class where TResult : class
    {
        Task<TResult> GetListAsync(Tfilter filter);
        Task<IEnumerable<TResult>> GetAll(Tfilter filter);
        Task<TResult> GetByUidAsync(Guid uid);
        Task<TResult> AddAsync(Tvm entity);
        Task<TResult> UpdateAsync(Tvm entity, long id);
        Task<TResult> UpdateAsync(Tvm entity, Guid id);
        Task<IEnumerable<SelectOption>> GetSelectOptions();
    }
}
