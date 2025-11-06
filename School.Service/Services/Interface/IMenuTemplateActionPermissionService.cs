// <copyright file="IMenuTemplateActionPermissionService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>07-03-2025</date>
// <summary>Interface for menu templates action permission controller</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.Data.ViewModels;

namespace School.Tenant.Service.Services.Interface
{
    public interface IMenuTemplateActionPermissionService : IVmService<MenuTemplateActionPermission, MenuTemplateActionPermissionVm, TemplatePermissionFilter, Result<MenuTemplateActionPermissionResult>>
    {
    }
}
