// <copyright file="ProxyClassTeacherController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2025 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>07-04-2025</date>
// <summary>Proxy class teacher controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Proxy class teacher controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class ProxyClassTeacherController : BaseTenantVmController<ProxyClassTeacher, ProxyClassTeacher, Filter, Result<ProxyClassTeacher>>
    {
        #region 'Initialization'
        /// <summary>
        /// Proxy Class Teacher Tenant Service Instance 
        /// </summary>
        protected readonly IProxyClassTeacherService _proxyClassTeacherService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the proxy class teacher controller 
        /// </summary>
        /// <param name="proxyClassTeacherService"></param>
        /// <param name="callerService"></param>
        public ProxyClassTeacherController(IProxyClassTeacherService proxyClassTeacherService, ICallerService callerService)
            : base(proxyClassTeacherService, callerService)
        {
            _proxyClassTeacherService = proxyClassTeacherService;
        }
        #endregion
    }
}
