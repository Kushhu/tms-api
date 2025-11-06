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
    public class EmployeeController : BaseTenantVmController<Employee, Employee, Filter, Result<Employee>>
    {
        #region 'Initialization'
        /// <summary>
        /// Employee Tenant Service Instance 
        /// </summary>
        protected readonly IEmployeeService _employeeService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the Education year controller 
        /// </summary>
        /// <param name="employeeService"></param>
        /// <param name="callerService"></param>
        public EmployeeController(IEmployeeService employeeService, ICallerService callerService)
            : base(employeeService, callerService)
        {
            _employeeService = employeeService;
        }
        #endregion

        #region 'Functions'
        /// <summary>
        /// Create new record with image
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost()]
        [ValidateModelState]
        public override async Task<Response<Result<Employee>>> CreateAsync([FromForm] Employee model)
        {
            return Succeeded(await _employeeService.AddAsync(model), Message.AddSuccess);
        }

        /// <summary>
        /// Get employee Id Card detail
        /// </summary>
        /// <param name="employeeId"></param>
        [HttpGet("id-card/{employeeId}")]
        [ValidateModelState]
        public async Task<Response> getEmployeeIdCardDetail(Guid employeeId)
        {
            return await _employeeService.GetEmployeeIdCardDetails(employeeId);
        }

        /// <summary>
        /// Update record with image
        /// </summary>
        /// <param name="model"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        [HttpPut("{uid}")]
        [ValidateModelState]
        public override async Task<Response<Result<Employee>>> UpdateAsync([FromForm] Employee model, Guid uid)
        {
            return Succeeded(await _employeeService.UpdateAsync(model, uid), Message.UpdateSuccess);
        }

        /// <summary>
        /// Get employee list based on school
        /// </summary>
        [HttpPost("school-employee")]
        [ValidateModelState]
        public async Task<Response<Result<Employee>>> GetBySchoolId([FromBody] UserFilter filter)
        {
            return await _employeeService.GetBySchoolId(filter);
        }
        /// <summary>
        /// Uploads an Excel file and adds valid Employee records.
        /// </summary>
        [HttpPost("upload")]
        public async Task<Response<List<Employee>>> UploadEmployeeExcel([FromBody] List<EmployeeExcelInputVm> data)
        {
            return await _employeeService.ProcessExcelFileAsync(data);
        }
        #endregion
    }
}
