// <copyright file="IClassSessionService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>13-06-2024</date>
// <summary>Interface for class session controller</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Responses;
using School.Data.Results;
using School.Data.ViewModels;

namespace School.Tenant.Service.Services.Interface
{
    public interface IClassSessionService : IVmService<ClassSession, ClassSessionVm, ClassFilter, Result<ClassSessionResult>>
    {
        Task<Response<Result<SessionCardResult>>> GetAllClassSessions(ClassFilter filter);
    }
}
