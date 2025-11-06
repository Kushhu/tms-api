// <copyright file="CategoryController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>30-06-2024</date>
// <summary>Category controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Category controller
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class CategoryController : BaseTenantVmController<Category, Category, Filter, Result<Category>>
    {
        #region 'Initialization'
        /// <summary>
        /// Category Tenant Service Instance 
        /// </summary>
        protected readonly ICategoryService _categoryService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the category controller 
        /// </summary>
        /// <param name="categoryService"></param>
        /// <param name="callerService"></param>
        public CategoryController(ICategoryService categoryService, ICallerService callerService)
            : base(categoryService, callerService)
        {
            _categoryService = categoryService;
        }
        #endregion
    }
}
