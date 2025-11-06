// <copyright file="AccountTypeController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Prerak</author>
// <date>12-07-2024</date>
// <summary>AccountTypeController</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// AccountTypeController
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class AccountTypeController : BaseTenantVmController<AccountType, AccountType, Filter, Result<AccountType>>
    {
        #region 'Initialization'
        /// <summary>
        /// AccountType Tenant Service Instance 
        /// </summary>
        protected readonly IAccountTypeService _accountTypeService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the AccountType controller 
        /// </summary>
        /// <param name="accountTypeService"></param>
        /// <param name="callerService"></param>
        public AccountTypeController(IAccountTypeService accountTypeService, ICallerService callerService)

            : base(accountTypeService, callerService)
        {
            _accountTypeService = accountTypeService;
        }
        #endregion
    }
}

