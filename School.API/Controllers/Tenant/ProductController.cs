// <copyright file="ProductController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Prerak</author>
// <date>14-10-2024</date>
// <summary>Product controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Product controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class ProductController : BaseTenantVmController<Product, Product, Filter, Result<Product>>
    {
        #region 'Initialization'
        /// <summary>
        /// Product Tenant Service Instance 
        /// </summary>
        protected readonly IProductService _productService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the Product controller 
        /// </summary>
        /// <param name="productService"></param>
        /// <param name="callerService"></param>
        public ProductController(IProductService productService, ICallerService callerService)
            : base(productService, callerService)
        {
            _productService = productService;
        }
        #endregion
    }
}
