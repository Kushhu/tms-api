// <copyright file="FirebaseConfigController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>13-02-2025</date>
// <summary>firebase config controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Models;
using School.Data.Responses;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Firebase Config controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class FirebaseConfigController : Controller
    {
        #region 'Initialization'
        /// <summary>
        /// Firebase config Tenant Service Instance 
        /// </summary>
        protected readonly IFirebaseConfigService _firebaseConfigService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the firebase config controller 
        /// </summary>
        /// <param name="firebaseConfigService"></param>
        /// <param name="callerService"></param>
        public FirebaseConfigController(IFirebaseConfigService firebaseConfigService)
        {
            _firebaseConfigService = firebaseConfigService;
        }
        #endregion

        #region 'Function'
        /// <summary>
        /// Get firebase configuration
        /// </summary>
        [HttpGet("config")]
        public Response<FirebaseConfig> GetFirebaseConfig()
        {
            return _firebaseConfigService.GetFirebaseConfig();
        }
        #endregion
    }
}
