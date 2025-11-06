// <copyright file="ITenantSmsConfigService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Yash</author>
// <date>20-02-2024</date>
// <summary>Interface for Tenanat Wise SMS Config controller</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.Data.ViewModels;

namespace School.Tenant.Service.Services.Interface
{
    public interface ITenantSmsConfigService : IVmService<TenantSmsConfig, TenantSmsConfigLinkVm, Filter, Result<TenantSmsConfigLinkResult>>
    {
    }
}
