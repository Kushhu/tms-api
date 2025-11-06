// <copyright file="BaseMasterVmController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Ruchit</author>
// <date>24-05-2024</date>
// <summary>Base master action controller class</summary>

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using School.API.Filters;
using School.Data.Constants;
using School.Data.Entities;
using School.Data.Responses;
using School.JWT;
using School.Master.Services;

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
    public class BaseMasterVmController<T, Tvm, Tfilter, TResult> : BaseMasterController<T> where T : class where Tvm : class where Tfilter : class where TResult : class
    {
        #region 'Initialization'
        /// <summary>
        /// VM service instance
        /// </summary>
        protected readonly IMasterVmService<T, Tvm, Tfilter, TResult> _masterVmService;
        #endregion

        #region 'Constructor'
        /// <summary>
        /// BaseVmController Constructor
        /// </summary>
        /// <param name="masterVmService"></param>
        /// <param name="callerService"></param>
        public BaseMasterVmController(
            IMasterVmService<T, Tvm, Tfilter, TResult> masterVmService, 
            ICallerService callerService) 
            : base(masterVmService, callerService)
        {
            _masterVmService = masterVmService;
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
            return Succeeded(await _masterVmService.GetAll(model));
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
                return Succeeded(await _masterVmService.GetByUidAsync(Uid));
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
            return Succeeded(await _masterVmService.GetSelectOptions());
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
            return Succeeded(await _masterVmService.AddAsync(model), Message.AddSuccess);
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
            return Succeeded(await _masterVmService.UpdateAsync(model, id), Message.UpdateSuccess);
        }
        #endregion
    }
}
