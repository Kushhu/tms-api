// <copyright file="ClassStudentLinkHistoryService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>13-06-2024</date>
// <summary>Implementation of class student list history operation</summary>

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
    /// Implementation of the Class Student Link History Service
    /// </summary>
    public class ClassStudentLinkHistoryService : VmService<ClassStudentLinkHistory, ClassStudentLinkHistory, Filter, Result<ClassStudentLinkHistory>>, IClassStudentLinkHistoryService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the ClassStudentLinkHistoryService
        /// </summary>
        /// <param name="classStudentLinkHistoryRepository"></param>
        /// <param name="callerService"></param>
        public ClassStudentLinkHistoryService(IRepository<ClassStudentLinkHistory, TenantContext> classStudentLinkHistoryRepository, ICallerService callerService)
            : base(classStudentLinkHistoryRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the class student link histry
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the class student link history matching filter</returns>
        public override async Task<Result<ClassStudentLinkHistory>> GetListAsync(Filter filter)
        {
            IQueryable<ClassStudentLinkHistory> query = (await GetAll())
                                                .Contains<ClassStudentLinkHistory>(filter, WhereContains)
                                                .Sort<ClassStudentLinkHistory>(filter);

            return new Result<ClassStudentLinkHistory>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<ClassStudentLinkHistory>(filter));
        }

        /// <summary>
        /// Get Class Student Link History
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<ClassStudentLinkHistory>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.ClassStudentLinkHistory.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter Class Student Link History
        /// </summary>
        /// <param name="query">IQueryable<ClassStudentLinkHistory></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<ClassStudentLinkHistory> WhereContains(IQueryable<ClassStudentLinkHistory> query, string k)
        {
            return query.Where(x => (
                x.ClassFee.ToString()!.Contains(k)
            ));
        }
        #endregion
    }
}
