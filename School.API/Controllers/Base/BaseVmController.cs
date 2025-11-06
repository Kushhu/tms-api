using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using School.API.Filters;
using School.Data.Constants;
using School.Data.Entities;
using School.Data.Responses;
using School.JWT;
using School.Tenant.Services;

namespace School.API.Controllers
{
    /// <summary>
    /// Base View Model Controller
    /// </summary>
    /// <typeparam name="T">Entity Type</typeparam>
    /// <typeparam name="Tvm">ViewModel Type</typeparam>
    /// <typeparam name="Tfilter">Filter Type</typeparam>
    /// <typeparam name="TResult">Result Type</typeparam>
    [Authorize]
    public class BaseVmController<T, Tvm, Tfilter, TResult> : BaseController<T> where T : class where Tvm : class where Tfilter : class where TResult : class
    {
        #region 'Initialization'
        /// <summary>
        /// VM service instance
        /// </summary>
        protected readonly IVmService<T, Tvm, Tfilter, TResult> _vmService;
        #endregion

        #region 'Constructor'
        /// <summary>
        /// BaseVmController Constructor
        /// </summary>
        /// <param name="vmService"></param>
        /// <param name="callerService"></param>
        public BaseVmController(
            IVmService<T, Tvm, Tfilter, TResult> vmService, 
            ICallerService callerService) 
            : base(vmService, callerService)
        {
            _vmService = vmService;
        }
        #endregion

        #region 'CRUD Api'
        /// <summary>
        /// Get all class
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost("get")]
        public async Task<Response<IEnumerable<TResult>>> GetAllAsync([FromBody] Tfilter model)
        {
            return Succeeded(await _vmService.GetAll(model));
        }

        /// <summary>
        /// Get record by Guid
        /// </summary>
        /// <returns></returns>
        [HttpGet("id/{uid}")]
        [ValidateModelState]
        public async Task<Response<TResult>?> GetByUidAsync(string uid)
        {
            if (Guid.TryParse(uid, out Guid Uid))
            {
                return Succeeded(await _vmService.GetByUidAsync(Uid));
            }

            return null;
        }

        /// <summary>
        /// Get all select options
        /// </summary>
        /// <returns></returns>
        [HttpGet("select-option")]
        public async Task<Response<IEnumerable<SelectOption>>> GetSelectOptions()
        {
            return Succeeded(await _vmService.GetSelectOptions());
        }

        /// <summary>
        /// Create new record
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost("create")]
        [ValidateModelState]
        public async Task<Response<TResult>> CreateAsync([FromBody] Tvm model)
        {
            return Succeeded(await _vmService.AddAsync(model), Message.AddSuccess);
        }

        /// <summary>
        /// update record
        /// </summary>
        /// <param name="model"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPut("{id}/update")]
        [ValidateModelState]
        public async Task<Response<TResult>> UpdateAsync([FromBody] Tvm model, long id)
        {
            return Succeeded(await _vmService.UpdateAsync(model, id), Message.UpdateSuccess);
        }
        #endregion
    }
}
