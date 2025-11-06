// <copyright file="TenantVmController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Ruchit</author>
// <date>24-05-2024</date>
// <summary>Base tenant action controller class</summary>

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using School.API.Filters;
using School.Data.Constants;
using School.Data.Entities;
using School.Data.Responses;
using School.JWT;
using School.Tenant.Service;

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
    public abstract class BaseTenantVmController<T, Tvm, Tfilter, TResult> : BaseActionController where T : class where Tvm : class where Tfilter : class where TResult : class
    {
        #region 'Initialization'
        /// <summary>
        /// Vm Service Instance
        /// </summary>
        private readonly IVmService<T, Tvm, Tfilter, TResult> _vmService;

        /// <summary>
        /// Caller Service Instance
        /// </summary>
        private readonly ICallerService _callerService;
        #endregion

        #region 'Constructor'
        /// <summary>
        /// BaseVmController Constructor
        /// </summary>
        /// <param name="vmService"></param>
        /// <param name="callerService"></param>
        public BaseTenantVmController(
            IVmService<T, Tvm, Tfilter, TResult> vmService, 
            ICallerService callerService) 
        {
            _vmService = vmService;
            _callerService = callerService;
        }
        #endregion

        #region 'CRUD Api'
        /// <summary>
        /// Get all the records
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<Response<IEnumerable<T>>> GetAll()
        {
            return Succeeded(await _vmService.GetAllAsync());
        }

        /// <summary>
        /// Get all the records with paged result
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost("list")]
        public async Task<Response<TResult>> GetListAsync([FromBody] Tfilter model)
        {
            return Succeeded(await _vmService.GetListAsync(model));
        }

        /// <summary>
        /// Get record by Guid
        /// </summary>
        /// <returns></returns>
        [HttpGet("{uid}")]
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
        /// Create new record
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost()]
        [ValidateModelState]
        public virtual async Task<Response<TResult>> CreateAsync([FromBody] Tvm model)
        {
            return Succeeded(await _vmService.AddAsync(model), Message.AddSuccess);
        }

        /// <summary>
        /// Update existing recoord
        /// </summary>
        /// <param name="model">Model</param>
        /// <param name="uid">Guid of the Record</param>
        /// <returns></returns>
        [HttpPut("{uid}")]
        [ValidateModelState]
        public virtual async Task<Response<TResult>> UpdateAsync([FromBody] Tvm model, Guid uid)
        {
            return Succeeded(await _vmService.UpdateAsync(model, uid), Message.UpdateSuccess);
        }

        /// <summary>
        /// Delete existing record
        /// </summary>
        /// <param name="uid">Guid of the Record</param>
        /// <returns></returns>
        [HttpDelete("{uid}")]
        public virtual async Task<Response<T>> Delete(string uid)
        {
            if (!Guid.TryParse(uid, out Guid Uid))
            {
                return NotFound<T>(Message.DeleteError);
            }

            var entity = await _vmService.GetAsync(Uid);
            if (entity == null)
            {
                return NotFound<T>(Message.DeleteError);
            }

            await _vmService.DeleteAsync(entity, Uid);
            return Succeeded<T>(Message.DeleteSuccess);
        }

        /// <summary>
        /// Get all select options
        /// </summary>
        /// <returns></returns>
        [NonAction]
        [HttpGet("select-option")]
        public async Task<Response<IEnumerable<SelectOption>>> GetSelectOptions()
        {
            return Succeeded(await _vmService.GetSelectOptions());
        }
        #endregion
    }
}
