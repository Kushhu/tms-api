// <copyright file="IEmployeeEmergencyContactService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>13-06-2024</date>
// <summary>Interface for employee emergency contact controller</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;

namespace School.Tenant.Service.Services.Interface
{
    public interface IEmployeeEmergencyContactService : IVmService<EmployeeEmergencyContact, EmployeeEmergencyContact, Filter, Result<EmployeeEmergencyContact>>
    {
    }
}
