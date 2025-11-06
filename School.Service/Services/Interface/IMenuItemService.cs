// <copyright file="IMenuItem.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Yash</author>
// <date>07-10-2024</date>
// <summary>Interface for menu item controller</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;

namespace School.Tenant.Service.Services.Interface
{
    public interface IMenuItemService : IVmService<MenuItem, MenuItem, MenuItemFilter, Result<MenuItem>>
    {
    }
}