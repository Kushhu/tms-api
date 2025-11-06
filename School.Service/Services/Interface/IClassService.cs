// <copyright file="IClassService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>13-06-2024</date>
// <summary>Interface for class controller</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Responses;
using School.Data.Results;

namespace School.Tenant.Service.Services.Interface
{
    public interface IClassService : IVmService<Class, Class, ClassListFilter, Result<Class>>
    {
        Task<Response<ClassSelectResult>> GetClassShiftSectionCombinations(Guid educationYearId);
    }
}
