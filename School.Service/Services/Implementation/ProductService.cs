// <copyright file="ProductService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Prerak</author>
// <date>14-10-2024</date>
// <summary>Implementation of product interface</summary>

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
    /// Implementation of the product interface
    /// </summary>
    public class ProductService : VmService<Product, Product, Filter, Result<Product>>, IProductService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the ProductService
        /// </summary>
        /// <param name="productRepository"></param>
        /// <param name="callerService"></param>
        public ProductService(IRepository<Product, TenantContext> productRepository, ICallerService callerService)
            : base(productRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the product
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the product matching filter</returns>
        public override async Task<Result<Product>> GetListAsync(Filter filter)
        {
            IQueryable<Product> query = (await GetAll())
                                                .Contains<Product>(filter, WhereContains)
                                                .Sort<Product>(filter);

            return new Result<Product>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<Product>(filter));
        }

        /// <summary>
        /// Get Product
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<Product>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.Product.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter Product
        /// </summary>
        /// <param name="query">IQueryable<FeeMode></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<Product> WhereContains(IQueryable<Product> query, string k)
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
        public override void ValidateAdd(Product model)
        {
            base.ValidateAdd(model);
            CheckForDuplicateSerialNumber(model.SerialNumber!,null);
        }
        #endregion

        #region 'Update'
        /// <summary>
        /// Pre Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PreUpdateOperations(Product entity, Product model)
        {
            await base.PreUpdateOperations(entity, model);
            CheckForDuplicateSerialNumber(model.SerialNumber!, entity.Uid);
        }
        #endregion

        #region 'Private Function'

        /// <summary>
        /// Validation for duplicate name
        /// </summary>
        /// <param name="name"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        private async void CheckForDuplicateSerialNumber(string serialnumber, Guid? uid)
        {
           Product? products = (await GetAllAsync()).Where(f => f.SerialNumber!.Equals(serialnumber) && f.TenantId.Equals(_callerService.TenantId) && (!uid.HasValue || f.Uid != uid.Value)).FirstOrDefault();
            if (products != null)
            {
                throw new ValidationException(Message.DuplicateSerialNumber);
            }
        }

        #endregion
    }
}
