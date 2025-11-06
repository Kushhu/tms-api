// <copyright file="IAccountTypeService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Prerak</author>
// <date>12-07-2024</date>
// <summary>Implementation of IAccountTypeService interface</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;

namespace School.Tenant.Service
{
    
    public interface IAccountTypeService : IVmService<AccountType, AccountType, Filter, Result<AccountType>>
    {
    }
}
