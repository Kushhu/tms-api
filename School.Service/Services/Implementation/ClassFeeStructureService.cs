// <copyright file="ClassFeeStructureService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>13-06-2024</date>
// <summary>Implementation of class fee structure operation</summary>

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
    /// Implementation of the Class Fee Structure Service
    /// </summary>
    public class ClassFeeStructureService : VmService<ClassFeeStructure, ClassFeeStructure, Filter, Result<ClassFeeStructure>>, IClassFeeStructureService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the ClassFeeStructureService
        /// </summary>
        /// <param name="classFeeStructureRepository"></param>
        /// <param name="callerService"></param>
        public ClassFeeStructureService(IRepository<ClassFeeStructure, TenantContext> classFeeStructureRepository, ICallerService callerService)
            : base(classFeeStructureRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the class fee structure
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the class fee structure matching filter</returns>
        public override async Task<Result<ClassFeeStructure>> GetListAsync(Filter filter)
        {
            IQueryable<ClassFeeStructure> query = (await GetAll())
                                                .Contains<ClassFeeStructure>(filter, WhereContains)
                                                .Sort<ClassFeeStructure>(filter);

            return new Result<ClassFeeStructure>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<ClassFeeStructure>(filter));
        }

        /// <summary>
        /// Get Class Fee Structure
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<ClassFeeStructure>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.ClassFeeStructure.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter Class Fee Structure
        /// </summary>
        /// <param name="query">IQueryable<ClassFeeStructure></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<ClassFeeStructure> WhereContains(IQueryable<ClassFeeStructure> query, string k)
        {
            return query.Where(x => (
                x.FeeComponentId!.Contains(k)
            ));
        }
        #endregion
    }
}
