// <copyright file="IMenuComponent.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Yash</author>
// <date>14-10-2024</date>
// <summary>Interface for menu component controller</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;

namespace School.Tenant.Service.Services.Interface
{
    public interface IMenuComponentService : IVmService<MenuComponent, MenuComponent, Filter, Result<MenuComponent>>
    {
    }
}
