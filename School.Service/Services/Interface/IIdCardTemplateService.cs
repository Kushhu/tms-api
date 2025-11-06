// <copyright file="IIdCardTemplateService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Hiren</author>
// <date>11-03-2025</date>
// <summary>Interface for gender controller</summary>


using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Responses;
using School.Data.Results;
using School.Data.ViewModels;

namespace School.Tenant.Service.Services.Interface
{
    public interface IIdCardTemplateService : IVmService<IdCardTemplate, IdCardTemplate, Filter, Result<IdCardTemplate>>
    {
        Task<Response> GetFileContent([FromBody] TemplateFilter filter);
    }
}
