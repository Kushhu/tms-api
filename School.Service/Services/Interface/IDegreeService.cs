// <copyright file="IDegreeService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Prerak</author>
// <date>10-07-2024</date>
// <summary>Implementation of IDegree interface</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;

namespace School.Tenant.Service.Services.Interface
{
    public interface IDegreeService : IVmService<Degree, Degree, Filter, Result<Degree>>
    {
    }
}
