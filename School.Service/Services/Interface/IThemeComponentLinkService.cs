// <copyright file="IThemeComponentLinkService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>08-08-2024</date>
// <summary>Interface for theme component link controller</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.Data.ViewModels;

namespace School.Tenant.Service.Services.Interface
{
    public interface IThemeComponentLinkService : IVmService<ThemeComponentLink, ThemeComponentLinkVm, ThemeFilter, Result<ThemeComponentLinkResult>>
    {
    }
}
