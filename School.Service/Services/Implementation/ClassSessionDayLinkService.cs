// <copyright file="ClassSessionDayLinkService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>13-06-2024</date>
// <summary>Implementation of class session daily link operation</summary>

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
    /// Implementation of the Class Session Daily Link Service
    /// </summary>
    public class ClassSessionDayLinkService : VmService<ClassSessionDayLink, ClassSessionDayLink, Filter, Result<ClassSessionDayLink>>, IClassSessionDayLinkService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the ClassSessionDayLinkService
        /// </summary>
        /// <param name="ClassSessionDayLinkService"></param>
        /// <param name="callerService"></param>
        public ClassSessionDayLinkService(IRepository<ClassSessionDayLink, TenantContext> ClassSessionDayLinkService, ICallerService callerService)
            : base(ClassSessionDayLinkService, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the class session daily link
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the class session daily link matching filter</returns>
        public override async Task<Result<ClassSessionDayLink>> GetListAsync(Filter filter)
        {
            IQueryable<ClassSessionDayLink> query = (await GetAll())
                                                .Contains<ClassSessionDayLink>(filter, WhereContains)
                                                .Sort<ClassSessionDayLink>(filter);

            return new Result<ClassSessionDayLink>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<ClassSessionDayLink>(filter));
        }

        /// <summary>
        /// Get Class Session Daily Link
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<ClassSessionDayLink>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.ClassSessionDayLink.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter Class Session Daily Link
        /// </summary>
        /// <param name="query">IQueryable<ClassSessionDayLink></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<ClassSessionDayLink> WhereContains(IQueryable<ClassSessionDayLink> query, string k)
        {
            return query.Where(x => (
                x.StartTime!.Contains(k) ||
                x.EndTime!.Contains(k) ||
                x.Day!.Contains(k) 
            ));
        }
        #endregion
    }
}
