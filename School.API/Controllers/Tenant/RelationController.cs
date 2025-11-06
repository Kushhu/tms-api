// <copyright file="RelationController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Prerak</author>
// <date>10-07-2024</date>
// <summary>Relation controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Relation controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class RelationController : BaseTenantVmController<Relation, Relation, Filter, Result<Relation>>
    {
        #region 'Initialization'
        /// <summary>
        /// Relation Tenant Service Instance 
        /// </summary>
        protected readonly IRelationService _relationService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the relation controller 
        /// </summary>
        /// <param name="relationService"></param>
        /// <param name="callerService"></param>
        public RelationController(IRelationService relationService, ICallerService callerService)

            : base(relationService, callerService)
        {
            _relationService = relationService;
        }
        #endregion
    }
}
