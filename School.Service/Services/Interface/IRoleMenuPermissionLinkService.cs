// <copyright file="IRoleMenuPermissionLinkService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>14-10-2024</date>
// <summary>Interface for role menu permission link controller</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Responses;
using School.Data.Results;
using School.Data.ViewModels;

namespace School.Tenant.Service.Services.Interface
{
    public interface IRoleMenuPermissionLinkService : IVmService<RoleMenuPermissionLink, RoleMenuPermissionsVm, Filter, Result<RoleMenuPermissionLinkResult>>
    {
        Task<Response> GetPermissionByRole(Guid roleId);
    }
}
