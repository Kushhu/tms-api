// <copyright file="DesignationController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Prerak</author>
// <date>20-09-2024</date>
// <summary>Designation controller</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    public class DesignationController : BaseTenantVmController<Designation,Designation,Filter,Result<Designation>>
    {
        #region 'Initialization'
        /// <summary>
        /// Designation Tenant Service Instance 
        /// </summary>
        protected readonly IDesignationService _designationService;

        #endregion


        #region 'Constructor'
        /// <summary>
        /// Constructor of the Designation controller 
        /// </summary>
        /// <param name="designationService"></param>
        /// <param name="callerService"></param>
        public DesignationController(IDesignationService designationService, ICallerService callerService)
            : base(designationService, callerService)
        {
            _designationService = designationService;
        }
        #endregion

    }
}
