// <copyright file="ClassShiftLinkService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>27-07-2024</date>
// <summary>Implementation of class shift Link operation</summary>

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
    /// Implementation of the Class shift link Service
    /// </summary>
    public class ClassShiftLinkService : VmService<ClassShiftLink, ClassShiftLink, Filter, Result<ClassShiftLink>>, IClassShiftLinkService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the ClassShiftLinkService
        /// </summary>
        /// <param name="classSubjectRepository"></param>
        /// <param name="callerService"></param>
        public ClassShiftLinkService(IRepository<ClassShiftLink, TenantContext> classSubjectRepository, ICallerService callerService)
            : base(classSubjectRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the class shift link
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the class shift matching filter</returns>
        public override async Task<Result<ClassShiftLink>> GetListAsync(Filter filter)
        {
            IQueryable<ClassShiftLink> query = (await GetAll())
                                                .Contains<ClassShiftLink>(filter, WhereContains)
                                                .Sort<ClassShiftLink>(filter);

            return new Result<ClassShiftLink>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<ClassShiftLink>(filter));
        }

        /// <summary>
        /// Get Class Shift Link
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<ClassShiftLink>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.ClassShiftLink.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter Class Shift Link
        /// </summary>
        /// <param name="query">IQueryable<ClassSubject></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<ClassShiftLink> WhereContains(IQueryable<ClassShiftLink> query, string k)
        {
            return query.Where(x => (
                x.ShiftId.ToString()!.Contains(k)
            ));
        }
        #endregion
    }
}
