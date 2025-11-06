// <copyright file="IIdCardTemplateLinkService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Hiren</author>
// <date>07-03-2025</date>
// <summary>Interface for gender controller</summary>


using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.Data.ViewModels;

namespace School.Tenant.Service.Services.Interface
{
    public interface IIdCardTemplateLinkService : IVmService<IdCardTemplateLink, IdCardTemplateLink, Filter, Result<IdCardTemplateLink>>
    {
    }
}
