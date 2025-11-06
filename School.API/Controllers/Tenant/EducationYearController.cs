using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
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
    public class EducationYearController : BaseTenantVmController<EducationYear, EducationYear, Filter, Result<EducationYear>>
    {
        #region 'Initialization'
        /// <summary>
        /// Education year Tenant Service Instance 
        /// </summary>
        protected readonly IEducationYearService _educationYearService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the Education year controller 
        /// </summary>
        /// <param name="educationYearService"></param>
        /// <param name="callerService"></param>
        public EducationYearController(IEducationYearService educationYearService, ICallerService callerService) 
            : base(educationYearService, callerService)
        {
            _educationYearService = educationYearService;
        }
        #endregion
    }
}
