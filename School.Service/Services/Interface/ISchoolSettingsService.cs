// <copyright file="ISchoolSettingsService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2025 All Rights Reserved
// </copyright>
// <author>Hiren</author>
// <date>05-04-2025</date>
// <summary>Interface for School Settings controller</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.Data.ViewModels;

namespace School.Tenant.Service.Services.Interface
{
    public interface ISchoolSettingsService : IVmService<SchoolSettings, SchoolSettingsVm, Filter, Result<SchoolSettings>>
    {
        Task<SchoolSettings> HandleSchoolSettingsAsync(SchoolSettingsVm vm);
        Task<Result<SchoolSettingsVm>> GetAllSchoolSettingsAsync();

    }
}