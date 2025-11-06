// <copyright file="IRoleMenuComponentPermissionLinkService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>16-10-2024</date>
// <summary>Interface for role menu item component permission link controller</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.Data.ViewModels;

namespace School.Tenant.Service.Services.Interface
{
    public interface IRoleMenuComponentPermissionLinkService : IVmService<RoleMenuComponentPermissionLink, RoleMenuComponentPermissionLinkVm, Filter, Result<RoleMenuComponentPermissionLink>>
    {
    }
}
