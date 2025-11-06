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
    public class SubjectController : BaseTenantVmController<Subject, Subject, Filter, Result<Subject>>
    {
        #region 'Initialization'
        /// <summary>
        /// Subject Tenant Service Instance 
        /// </summary>
        protected readonly ISubjectService _subjectService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the Education year controller 
        /// </summary>
        /// <param name="subjectService"></param>
        /// <param name="callerService"></param>
        public SubjectController(ISubjectService subjectService, ICallerService callerService)
            : base(subjectService, callerService)
        {
            _subjectService = subjectService;
        }
        #endregion
    }
}
