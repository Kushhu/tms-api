// <copyright file="JobTypeService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>10-07-2024</date>
// <summary>Implementation of job type interface</summary>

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
    /// Implementation of the job type interface
    /// </summary>
    public class JobTypeService : VmService<JobType, JobType, Filter, Result<JobType>>, IJobTypeService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the JobTypeService
        /// </summary>
        /// <param name="jobTypeRepository"></param>
        /// <param name="callerService"></param>
        public JobTypeService(IRepository<JobType, TenantContext> jobTypeRepository, ICallerService callerService)
            : base(jobTypeRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the job type
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the job type matching filter</returns>
        public override async Task<Result<JobType>> GetListAsync(Filter filter)
        {
            IQueryable<JobType> query = (await GetAll())
                                                .Contains<JobType>(filter, WhereContains)
                                                .Sort<JobType>(filter);

            return new Result<JobType>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<JobType>(filter));
        }

        /// <summary>
        /// Get job type
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<JobType>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.JobType.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter gender
        /// </summary>
        /// <param name="query">IQueryable<JobType></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<JobType> WhereContains(IQueryable<JobType> query, string k)
        {
            return query.Where(x => (
                x.Name!.Contains(k)
            ));
        }
        #endregion
    }
}
