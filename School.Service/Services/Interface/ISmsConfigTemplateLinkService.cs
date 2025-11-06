// <copyright file="ISmsConfigTemplateLinkService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Yash</author>
// <date>20-02-2024</date>
// <summary>Interface for Tenanat SMS Config Templates controller</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;

namespace School.Tenant.Service.Services.Interface
{
    public interface ISmsConfigTemplateLinkService : IVmService<SmsConfigTemplateLink, SmsConfigTemplateLink, Filter, Result<SmsConfigTemplateLink>>
    {
    }
}
