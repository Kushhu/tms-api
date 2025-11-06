// <copyright file="IProductCategory.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Prerak</author>
// <date>15-10-2024</date>
// <summary>Interface for productCategory controller</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;

namespace School.Tenant.Service.Services.Interface
{
    public interface IProductCategoryService : IVmService<ProductCategory, ProductCategory,Filter,Result<ProductCategoryResult>>
    {
    }
}

