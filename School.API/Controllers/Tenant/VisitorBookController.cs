// <copyright file="VisitorBookController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Hiren</author>
// <date>17-12-2024</date>
// <summary>Visitor Book controller</summary>


using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Responses;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Visitor Book controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class VisitorBookController : BaseTenantVmController<VisitorBook, VisitorBook, VisitorBookFilter, Result<VisitorBook>>
    {
        #region 'Initialization'
        /// <summary>
        /// Vistior Book Tenant Service Instance 
        /// </summary>
        protected readonly IVisitorBookService _visitorBookService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the Vistor book controller 
        /// </summary>
        /// <param name="visitorBookService"></param>
        /// <param name="callerService"></param>
        public VisitorBookController(IVisitorBookService visitorBookService, ICallerService callerService)
            : base(visitorBookService, callerService)
        {
            _visitorBookService = visitorBookService;
        }

        #endregion

        #region 'Upload Excel'
        /// <summary>
        /// Uploads an Excel file and adds valid Visitor Book records.
        /// </summary>
        [HttpPost("upload")]
        public async Task<Response<List<VisitorBook>>> UploadExcel([FromBody] List<VisitorBook> data)
        {
            return await _visitorBookService.ProcessExcelFileAsync(data);
        }
        #endregion
    }
}
