// <copyright file="ClassFeeStructureHistoryService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>13-06-2024</date>
// <summary>Implementation of class fee structure history operation</summary>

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
    /// Implementation of the Class Fee Structure History Service
    /// </summary>
    public class ClassFeeStructureHistoryService : VmService<ClassFeeStructureHistory, ClassFeeStructureHistory, Filter, Result<ClassFeeStructureHistory>>, IClassFeeStructureHistoryService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the ClassFeeStructureHistoryService
        /// </summary>
        /// <param name="classFeeStructureHistryRepository"></param>
        /// <param name="callerService"></param>
        public ClassFeeStructureHistoryService(IRepository<ClassFeeStructureHistory, TenantContext> classFeeStructureHistryRepository, ICallerService callerService)
            : base(classFeeStructureHistryRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the class fee structure history
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the class fee structure history matching filter</returns>
        public override async Task<Result<ClassFeeStructureHistory>> GetListAsync(Filter filter)
        {
            IQueryable<ClassFeeStructureHistory> query = (await GetAll())
                                                .Contains<ClassFeeStructureHistory>(filter, WhereContains)
                                                .Sort<ClassFeeStructureHistory>(filter);

            return new Result<ClassFeeStructureHistory>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<ClassFeeStructureHistory>(filter));
        }

        /// <summary>
        /// Get Class Fee Structure Histry
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<ClassFeeStructureHistory>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.ClassFeeStructureHistory.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter Class Fee Structure Histry
        /// </summary>
        /// <param name="query">IQueryable<ClassFee></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<ClassFeeStructureHistory> WhereContains(IQueryable<ClassFeeStructureHistory> query, string k)
        {
            return query.Where(x => (
                x.Name!.Contains(k)
            ));
        }
        #endregion
    }
}
