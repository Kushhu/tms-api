// <copyright file="ProductCategoryService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Prerak</author>
// <date>15-10-2024</date>
// <summary>Implementation of productCategory interface</summary>

using Microsoft.EntityFrameworkCore;
using School.Data.Constants;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Queries;
using School.Data.Results;
using School.DB.Context;
using School.JWT;
using School.Repository;
using School.Tenant.Service.Services.Interface;
using System.ComponentModel.DataAnnotations;

namespace School.Tenant.Service.Services.Implementation
{
    /// <summary>
    /// Implementation of the productCategory interface
    /// </summary>
    public class ProductCategoryService : VmService<ProductCategory, ProductCategory, Filter, Result<ProductCategoryResult>>, IProductCategoryService
    {
        #region 'Declaration'
        private readonly IProductService _productService;
        #endregion
        #region 'Constructor'
        /// <summary>
        /// Constructor of the ProductCategoryService
        /// </summary>
        /// <param name="productCategoryRepository"></param>
        /// <param name="callerService"></param>
        public ProductCategoryService(IRepository<ProductCategory, TenantContext> productCategoryRepository, 
            ICallerService callerService, IProductService productService)
            : base(productCategoryRepository, callerService)
        {
            _productService = productService;
        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the ProductCategory
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the ProductCategory matching filter</returns>
        public override async Task<Result<ProductCategoryResult>> GetListAsync(Filter filter)
        {
            IQueryable<ProductCategory> query = (await GetAll())
                                                .Contains<ProductCategory>(filter, WhereContains)
                                                .Sort<ProductCategory>(filter);

            int totalCount = query.Count();
            query = query.Paging<ProductCategory>(filter);

            IQueryable<Product> queryProduct = (await _productService.GetAllAsync()).AsQueryable();

            var result = from category in query
                         join product in queryProduct on category.Uid equals product.ProductCategoryId into productGroup
                         select new ProductCategoryResult(category, productGroup.Count());                         

            return new Result<ProductCategoryResult>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: result);
        }

        /// <summary>
        /// Get ProductCategory
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<ProductCategory>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.ProductCategory.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter ProductCategory
        /// </summary>
        /// <param name="query">IQueryable<FeeMode></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<ProductCategory> WhereContains(IQueryable<ProductCategory> query, string k)
        {
            return query.Where(x => (
                x.Name!.Contains(k)
            ));
        }
        #endregion

        #region 'Add'
        /// <summary>
        /// Validate entity before create
        /// </summary>
        /// <param name="model"></param>
        public override void ValidateAdd(ProductCategory model)
        {
            base.ValidateAdd(model);
            CheckProductCategoryName(model.Name);
            CheckForDuplicateProductCategory(model.Name!, null);
        }
        #endregion

        #region 'Update'
        /// <summary>
        /// Pre Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PreUpdateOperations(ProductCategory entity, ProductCategory model)
        {
            await base.PreUpdateOperations(entity, model);
            CheckProductCategoryName(model.Name);
            CheckForDuplicateProductCategory(model.Name!, entity.Uid);
        }
        #endregion

        #region 'Private Function'
        /// <summary>
        /// Validation for duplicate name
        /// </summary>
        /// <param name="name"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        private void CheckForDuplicateProductCategory(string name, Guid? uid)
        {
            ProductCategory? productCategory = _repository.DbContext.ProductCategory.Where(f => !f.IsDeleted && f.Name!.Equals(name) && f.TenantId.Equals(_callerService.TenantId) && (!uid.HasValue || f.Uid != uid.Value)).FirstOrDefault();
            if (productCategory != null)
            {
                throw new ValidationException(Message.DuplicateProductCategory);
            }
        }

        /// <summary>
        /// Validation for null value
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        private void CheckProductCategoryName(string? name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ValidationException(Message.ProductCategoryNameNotNull);
            }
        }

        /// <summary>
        /// Return product category to product categoty result
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public override Result<ProductCategoryResult> ToEntityResult(ProductCategory entity)
        {
            List<Product> queryProduct = _productService.GetAllAsync().Result
                .Where(p => p.ProductCategoryId.Equals(entity.Uid))
                .ToList();

            ProductCategoryResult productCategory = new(entity, queryProduct.Count);
            return new Result<ProductCategoryResult>(productCategory);
        }

        /// <summary>
        /// Return product category to product categoty result
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        public override async Task<Result<ProductCategoryResult>> GetByUidAsync(Guid uid)
        {
            ProductCategory? category = await _repository.DbContext.ProductCategory.Where(p => p.Uid.Equals(uid)).FirstOrDefaultAsync();
            if (category == null)
            {
                throw new ValidationException(Message.NoProductCategoryAvl);
            }
            List<Product> queryProduct = _productService.GetAllAsync().Result
                .Where(p => p.ProductCategoryId.Equals(category.Uid))
                .ToList();

            ProductCategoryResult productCategoryResult = new ProductCategoryResult(category, queryProduct.Count);
            return new Result<ProductCategoryResult>(productCategoryResult);
        }

        #endregion
    }
}
