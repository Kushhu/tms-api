// <copyright file="IResignationApplicationService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>28-10-2024</date>
// <summary>Interface for resignation controller</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Responses;
using School.Data.Results;
using School.Data.ViewModels;

namespace School.Tenant.Service.Services.Interface
{

    public interface IResignationApplicationService : IVmService<ResignationApplication, ResignationApplication, Filter, Result<ResignationResult>>
    {
        Task<Response<ResignationApplication>> GetResignationPreview();
        Task<Response<ResignationApplication>> ChangeStatus(ResignationApplication resignation);
    }
}
