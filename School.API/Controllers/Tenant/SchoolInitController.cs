// <copyright file="SchoolInitController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Prerak</author>
// <date>27-12-2024</date>

using Microsoft.AspNetCore.Mvc;
using School.Tenant.Service.Services.Interface;
using School.Data.Responses;
using School.Data.ViewModels;

namespace School.API.Controllers.Tenant
{ /// <summary>
  /// Implementation of the SchoolInit Service
  /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class SchoolInitController : Controller
    {
        #region 'Initialization'
        /// <summary>
        /// SchoolInit Service Instance 
        /// </summary>
        protected readonly ISchoolInitService _schoolInitService;
        #endregion


        #region 'Constructor'
        /// <summary>
        /// Constructor of the SchoolInit controller 
        /// </summary>
        /// <param name="schoolInitService"></param>
        public SchoolInitController(ISchoolInitService schoolInitService)
        {
            _schoolInitService = schoolInitService;
        }
        #endregion

        #region 'Functions'
        /// <summary>
        /// Get Random Generated School 
        /// </summary>
        [HttpPost("generate-random-school")]
        public async Task<Response> GenerateRandomSchool([FromBody] SchoolInitVm schoolInit )
        {
            return await _schoolInitService.GenerateRandomSchool(schoolInit);
        }

        /// <summary>
        /// Checks if all master fields are filled for the logged-in admin.
        /// </summary>
        [HttpGet("check-master-fields")]
        public async Task<Response> CheckMasterFields()
        {
            return await _schoolInitService.CheckMasterFields();
        }

        #endregion
    }
}
