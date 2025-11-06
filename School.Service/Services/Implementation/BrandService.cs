// <copyright file="BrandService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Prerak</author>
// <date>14-10-2024</date>
// <summary>Implementation of Brand interface</summary>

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
    /// Implementation of the Brand interface
    /// </summary>
    public class BrandService : VmService<Brand, Brand, Filter, Result<Brand>>, IBrandService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the BrandService
        /// </summary>
        /// <param name="brandRepository"></param>
        /// <param name="callerService"></param>
        public BrandService(IRepository<Brand, TenantContext> brandRepository, ICallerService callerService)
            : base(brandRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the brand
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the brand matching filter</returns>
        public override async Task<Result<Brand>> GetListAsync(Filter filter)
        {
            IQueryable<Brand> query = (await GetAll())
                                                .Contains<Brand>(filter, WhereContains)
                                                .Sort<Brand>(filter);

            return new Result<Brand>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<Brand>(filter));
        }

        /// <summary>
        /// Get Brand
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<Brand>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.Brand.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter Brand
        /// </summary>
        /// <param name="query">IQueryable<Brand></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<Brand> WhereContains(IQueryable<Brand> query, string k)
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
        public override void ValidateAdd(Brand model)
        {
            base.ValidateAdd(model);
            CheckBrandName(model.Name);
            CheckForDuplicateBrand(model.Name!, null);
        }
        #endregion

        #region 'Update'
        /// <summary>
        /// Pre Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PreUpdateOperations(Brand entity, Brand model)
        {
            await base.PreUpdateOperations(entity, model);
            CheckBrandName(model.Name);
            CheckForDuplicateBrand(model.Name!, entity.Uid);
        }
        #endregion

        #region 'Private Function'
        /// <summary>
        /// Validation for duplicate name
        /// </summary>
        /// <param name="name"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        private void CheckForDuplicateBrand(string name, Guid? uid)
        {
            Brand? brand = _repository.DbContext.Brand.Where(f => !f.IsDeleted && f.Name!.Equals(name) && f.TenantId.Equals(_callerService.TenantId) && (!uid.HasValue || f.Uid != uid.Value)).FirstOrDefault();
            if (brand != null)
            {
                throw new ValidationException(Message.DuplicateBrand);
            }
        }

        /// <summary>
        /// Validation for null value
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        private void CheckBrandName(string? name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ValidationException(Message.BrandNameNotNull);
            }
        }
        #endregion
    }
}
