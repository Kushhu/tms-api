using Microsoft.AspNetCore.Mvc;
using School.API.Filters;
using School.Data.Constants;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Responses;
using School.Data.Results;
using School.Data.ViewModels;
using School.JWT;
using School.Tenant.Service;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// School controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class SchoolController : BaseTenantVmController<Data.Entities.School, SchoolVm, Filter, SchoolResult>
    {
        #region 'Initialization'
        /// <summary>
        /// School Tenant Service Instance 
        /// </summary>
        protected readonly ISchoolService _schoolService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the school controller 
        /// </summary>
        /// <param name="schoolService"></param>
        /// <param name="callerService"></param>
        public SchoolController(ISchoolService schoolService, ICallerService callerService) : base(schoolService, callerService)
        {
            _schoolService = schoolService;
        }
        #endregion

        #region 'Functions'
        /// <summary>
        /// Create new record
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost()]
        [ValidateModelState]
        public override async Task<Response<SchoolResult>> CreateAsync([FromForm] SchoolVm model)
        {
            return Succeeded(await _schoolService.AddAsync(model), Message.AddSuccess);
        }

        /// <summary>
        /// Update record
        /// </summary>
        /// <param name="model"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        [HttpPut("{uid}")]
        [ValidateModelState]
        public override async Task<Response<SchoolResult>> UpdateAsync([FromForm] SchoolVm model, Guid uid)
        {
            return Succeeded(await _schoolService.UpdateAsync(model, uid), Message.UpdateSuccess);
        }
        #endregion
    }
}
