// <copyright file="IThemeComponentService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>27-07-2024</date>
// <summary>Interface for theme component controller</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;

namespace School.Tenant.Service.Services.Interface
{
    public interface IThemeComponentService : IVmService<ThemeComponent, ThemeComponent, Filter, Result<ThemeComponent>>
    {
    }
}
