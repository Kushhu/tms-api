// <copyright file="CategoryService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>30-06-2024</date>
// <summary>Implementation of category interface</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Queries;
using School.Data.Results;
using School.DB.Context;
using School.JWT;
using School.Repository;
using School.Tenant.Service.Services.Interface;

namespace School.Tenant.Service.Services.Implementation
{
    /// <summary>
    /// Implementation of the category interface
    /// </summary>
    public class CategoryService : VmService<Category, Category, Filter, Result<Category>>, ICategoryService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the CategoryService
        /// </summary>
        /// <param name="categoryRepository"></param>
        /// <param name="callerService"></param>
        public CategoryService(IRepository<Category, TenantContext> categoryRepository, ICallerService callerService)
            : base(categoryRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the category
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the category matching filter</returns>
        public override async Task<Result<Category>> GetListAsync(Filter filter)
        {
            IQueryable<Category> query = (await GetAll())
                                                .Contains<Category>(filter, WhereContains)
                                                .Sort<Category>(filter);

            return new Result<Category>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<Category>(filter));
        }

        /// <summary>
        /// Get Category
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<Category>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.Category.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter Category
        /// </summary>
        /// <param name="query">IQueryable<Category></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<Category> WhereContains(IQueryable<Category> query, string k)
        {
            return query.Where(x => (
                x.Name!.Contains(k)
            ));
        }
        #endregion
    }
}
