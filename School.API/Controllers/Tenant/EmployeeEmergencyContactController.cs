// <copyright file="EmployeeEmergencyContactController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>13-06-2024</date>
// <summary>Employee emergency contact controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Employee emergency contact controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class EmployeeEmergencyContactController : BaseTenantVmController<EmployeeEmergencyContact, EmployeeEmergencyContact, Filter, Result<EmployeeEmergencyContact>>
    {
        #region 'Initialization'
        /// <summary>
        /// Employee Emergency Contact Tenant Service Instance 
        /// </summary>
        protected readonly IEmployeeEmergencyContactService _employeeEmergencyContactService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the employee emergency contact controller 
        /// </summary>
        /// <param name="employeeEmergencyContactService"></param>
        /// <param name="callerService"></param>
        public EmployeeEmergencyContactController(IEmployeeEmergencyContactService employeeEmergencyContactService, ICallerService callerService)
            : base(employeeEmergencyContactService, callerService)
        {
            _employeeEmergencyContactService = employeeEmergencyContactService;
        }
        #endregion
    }
}
