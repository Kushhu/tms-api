// <copyright file="IProxyClassTeacherService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>07-04-2025</date>
// <summary>Interface for proxy class teacher controller</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;

namespace School.Tenant.Service.Services.Interface
{
    public interface IProxyClassTeacherService : IVmService<ProxyClassTeacher, ProxyClassTeacher, Filter, Result<ProxyClassTeacher>>
    {
    }
}
