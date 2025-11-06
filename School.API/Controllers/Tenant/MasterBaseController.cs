
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Responses;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// MasterBase controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class MasterBaseController :Controller
    {
        #region 'Initialization'
        /// <summary>
        /// MasterBase Tenant Service Instance 
        /// </summary>
        protected readonly IMasterBaseService _masterBaseService;
        private readonly ICallerService _callerService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the MasterBase controller 
        /// </summary>
        /// <param name="masterBaseService"></param>
        /// <param name="callerService"></param>
        public MasterBaseController(IMasterBaseService masterBaseService, ICallerService callerService)

        {
            _masterBaseService = masterBaseService;
            _callerService = callerService;
        }
        #endregion


        #region 'Get'
        /// <summary>
        /// </summary>
        /// <returns></returns>
        [Authorize]
        [HttpGet]
        public async Task<Response<MasterBaseResult>> GetAll() => await _masterBaseService.GetAll();

        /// <summary>
        /// </summary>
        /// <returns></returns>
        [Authorize]
        [HttpGet("bloodgroup")]
        public async Task<Response<List<BloodGroup>>> GetBloodGroup() => await _masterBaseService.GetBloodGroup();

        /// <summary>
        /// </summary>
        /// <returns></returns>
        [Authorize]
        [HttpGet("degree")]
        public async Task<Response<List<Degree>>> GetDegree() => await _masterBaseService.GetDegree();

        /// <summary>
        /// </summary>
        /// <returns></returns>
        [Authorize]
        [HttpGet("relation")]
        public async Task<Response<List<Relation>>> GetRelation() => await _masterBaseService.GetRelation();

        /// <summary>
        /// </summary>
        /// <returns></returns>
        [Authorize]
        [HttpGet("jobTypes")]
        public async Task<Response<List<JobType>>> GetJobTypes() => await _masterBaseService.GetJobTypes();

        /// <summary>
        /// </summary>
        /// <returns></returns>
        [Authorize]
        [HttpGet("casts")]
        public async Task<Response<List<Cast>>> GetCast() => await _masterBaseService.GetCast();

        /// <summary>
        /// </summary>
        /// <returns></returns>
        [Authorize]
        [HttpGet("gender")]
        public async Task<Response<List<Gender>>> GetGender() => await _masterBaseService.GetGender();

        /// <summary>
        /// </summary>
        /// <returns></returns>
        [Authorize]
        [HttpGet("religion")]
        public async Task<Response<List<Religion>>> GetReligion() => await _masterBaseService.GetReligion();

        /// <summary>
        /// </summary>
        /// <returns></returns>
        [Authorize]
        [HttpGet("category")]
        public async Task<Response<List<Category>>> GetCategory() => await _masterBaseService.GetCategory();

        /// <summary>
        /// </summary>
        /// <returns></returns>
        [Authorize]
        [HttpGet("accountType")]
        public async Task<Response<List<AccountType>>> GetAccountType() => await _masterBaseService.GetAccountType();

        /// <summary>
        /// </summary>
        /// <returns></returns>
        [Authorize]
        [HttpGet("feemode")]
        public async Task<Response<List<FeeMode>>> GetFeeMode() => await _masterBaseService.GetFeeMode();
        
        /// <summary>
        /// </summary>
        /// <returns></returns>
        [Authorize]
        [HttpGet("feetype")]
        public async Task<Response<List<FeeType>>> GetFeeType() => await _masterBaseService.GetFeeType();

        /// <summary>
        /// </summary>
        /// <returns></returns>
        [Authorize]
        [HttpGet("designation")]
        public async Task<Response<List<Designation>>> GetDesignation() => await _masterBaseService.GetDesignation();

        /// <summary>
        /// </summary>
        /// <returns></returns>
        [Authorize]
        [HttpGet("resulttype")]
        public async Task<Response<List<ResultType>>> GetResultType() => await _masterBaseService.GetResultType();

        /// <summary>
        /// </summary>
        /// <returns></returns>
        [Authorize]
        [HttpGet("education-year")]
        public async Task<Response<List<EducationYear>>> GetEducationYear() => await _masterBaseService.GetEducationYear();

        /// <summary>
        /// </summary>
        /// <returns></returns>
        [Authorize]
        [HttpGet("leave-status")]
        public async Task<Response<List<LeaveStatus>>> GetLeaveStatus() => await _masterBaseService.GetLeaveStatus();

        /// <summary>
        /// </summary>
        /// <returns></returns>
        [Authorize]
        [HttpGet("leave-timeslot")]
        public async Task<Response<List<LeaveTimeSlot>>> GetLeaveTimeSlot() => await _masterBaseService.GetLeaveTimeSlot();

        /// <summary>
        /// </summary>
        /// <returns></returns>
        [Authorize]
        [HttpGet("leave-type")]
        public async Task<Response<List<LeaveType>>> GetLeaveType() => await _masterBaseService.GetLeaveType();

        #endregion
    }

}

