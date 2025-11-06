// <copyright file="IUserDetailService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Ruchit</author>
// <date>30-06-2024</date>
// <summary>Interface for user detail service</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;

namespace School.Tenant.Service
{
    public interface IUserDetailService : IVmService<UserDetail, UserDetail, Filter, Result<UserDetail>>
    {
        
    }
}
