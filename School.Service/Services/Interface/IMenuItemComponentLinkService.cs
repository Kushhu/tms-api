// <copyright file="IMenuItemComponentLinkService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Yash</author>
// <date>15-10-2024</date>
// <summary>Interface for MenuItemComponentLink service</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.Data.ViewModels;

namespace School.Tenant.Service.Services.Interface
{
    public interface IMenuItemComponentLinkService : IVmService<MenuItemComponentLink, MenuItemComponentLinkVm, MenuItemFilter, Result<MenuItemComponentLinkResult>>
    {
    }
}
