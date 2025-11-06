using School.Data.Entities;
using School.DB.Context;

namespace School.Master.Services
{
    public interface IMasterVmService<T, Tvm, Tfilter, TResult> : IMasterService<T, MasterContext> where T : class where Tvm : class where Tfilter : class where TResult : class
    {
        Task<IEnumerable<TResult>> GetAll(Tfilter filter);
        Task<TResult> GetByUidAsync(Guid uid);
        Task<TResult> AddAsync(Tvm entity);
        Task<TResult> UpdateAsync(Tvm entity, long id);
        Task<IEnumerable<SelectOption>> GetSelectOptions();
    }
}
