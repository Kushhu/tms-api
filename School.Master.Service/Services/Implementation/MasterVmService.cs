using School.Core.Extention;
using School.Data.Entities;
using School.Data.Filters;
using School.DB.Context;
using School.Repository;

namespace School.Master.Services
{
    public abstract class MasterVmService<T, Tvm, Tfilter, TResult> : MasterService<T, MasterContext>, IMasterVmService<T, Tvm, Tfilter, TResult> where T : class where Tvm : class where Tfilter : class where TResult : class
    {
        #region 'Constructor'
        public MasterVmService(
            IRepository<T, MasterContext> repository) 
            : base(repository)
        {
          
        }
        #endregion

        public virtual async Task<IEnumerable<TResult>> GetAll(Tfilter filter)
        {
            return (await base.GetAllAsync(filter as Filter)).ToList().ToResult<T, TResult>();
        }

        public virtual async Task<TResult> GetByUidAsync(Guid uid)
        {
            return (await base.GetAsync(uid)).ToResult<T, TResult>();
        }

        public virtual async Task<TResult> AddAsync(Tvm model)
        {
            model.ToValidate<Tvm>();
            return (await base.AddAsync(model.ToEntity<T, Tvm>())).ToResult<T, TResult>();
        }

        public virtual async Task<TResult> UpdateAsync(Tvm model, long id)
        {
            model.ToValidate<Tvm>();
            return (await base.UpdateAsync(model.ToEntity<T, Tvm>())).ToResult<T, TResult>();
        }

        public virtual Task<IEnumerable<SelectOption>> GetSelectOptions()
        {
            throw new NotImplementedException();
        }
    }
}
