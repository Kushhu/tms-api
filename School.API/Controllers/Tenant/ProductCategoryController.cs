// <copyright file="ProductCategoryController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Prerak</author>
// <date>15-10-2024</date>
// <summary>ProductCategory controller</summary>


using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// ProductCategory controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class ProductCategoryController : BaseTenantVmController<ProductCategory, ProductCategory, Filter, Result<ProductCategoryResult>>
    {
        #region 'Initialization'
        /// <summary>
        /// ProductCategory Tenant Service Instance 
        /// </summary>
        protected readonly IProductCategoryService _productCategoryService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the ProductCategory controller 
        /// </summary>
        /// <param name="productCategoryService"></param>
        /// <param name="callerService"></param>
        public ProductCategoryController(IProductCategoryService productCategoryService, ICallerService callerService)
            : base(productCategoryService, callerService)
        {
            _productCategoryService = productCategoryService;
        }
        #endregion
    }
}

