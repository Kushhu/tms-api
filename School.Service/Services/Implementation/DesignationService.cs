// <copyright file="DesignationService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Prerak</author>
// <date>09-20-2024</date>
// <summary>Implementation of Designation interface</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Queries;
using School.Data.Results;
using School.DB.Context;
using School.JWT;
using School.Repository;

namespace School.Tenant.Service.Services.Implementation
{
    public class DesignationService : VmService<Designation,Designation,Filter,Result<Designation>>
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the DesignationService
        /// </summary>
        /// <param name="designationRepository"></param>
        /// <param name="callerService"></param>
        public DesignationService(IRepository<Designation, TenantContext> designationRepository, ICallerService callerService)
            : base(designationRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the Designation
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the Designation matching filter</returns>
        public override async Task<Result<Designation>> GetListAsync(Filter filter)
        {
            IQueryable<Designation> query = (await GetAll())
                                                .Contains<Designation>(filter, WhereContains)
                                                .Sort<Designation>(filter);

            return new Result<Designation>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<Designation>(filter));
        }

        /// <summary>
        /// Get Designation
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<Designation>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.Designation.Where(x => !x.IsDeleted));
            });
        }

        /// <summary>
        /// Filter Designation
        /// </summary>
        /// <param name="query">IQueryable<Designation></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<Designation> WhereContains(IQueryable<Designation> query, string k)
        {
            return query.Where(x => (
                x.Name!.Contains(k)
            ));
        }
        #endregion

    }
}
