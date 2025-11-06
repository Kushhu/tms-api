// <copyright file="StreamController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>18-06-2024</date>
// <summary>Stream controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Stream controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class StreamController : BaseTenantVmController<Streams, Streams, Filter, Result<Streams>>
    {
        #region 'Initialization'
        /// <summary>
        /// Streams Tenant Service Instance 
        /// </summary>
        protected readonly IStreamService _streamService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the stream controller 
        /// </summary>
        /// <param name="streamService"></param>
        /// <param name="callerService"></param>
        public StreamController(IStreamService streamService, ICallerService callerService)
            : base(streamService, callerService)
        {
            _streamService = streamService;
        }
        #endregion
    }
}
