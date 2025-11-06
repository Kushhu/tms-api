// <copyright file="BoardController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>06-08-2024</date>
// <summary>Board controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Board controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class BoardController : BaseTenantVmController<Board, Board, Filter, Result<Board>>
    {
        #region 'Initialization'
        /// <summary>
        /// Board Tenant Service Instance 
        /// </summary>
        protected readonly IBoardService _boardService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the board controller 
        /// </summary>
        /// <param name="boardService"></param>
        /// <param name="callerService"></param>
        public BoardController(IBoardService boardService, ICallerService callerService)
            : base(boardService, callerService)
        {
            _boardService = boardService;
        }
        #endregion
    }
}
