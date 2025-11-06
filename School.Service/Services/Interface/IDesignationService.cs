// <copyright file="IDesignationService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Prerak</author>
// <date>20-09-2024</date>
// <summary>Interface for IDesignationService</summary>


using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;

namespace School.Tenant.Service.Services.Interface
{
    public interface IDesignationService : IVmService<Designation, Designation, Filter, Result<Designation>>
    {
    }
}
