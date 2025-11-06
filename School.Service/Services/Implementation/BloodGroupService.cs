// <copyright file="BloodGroupService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>30-06-2024</date>
// <summary>Implementation of blood group interface</summary>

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
    /// Implementation of the blood group interface
    /// </summary>
    public class BloodGroupService : VmService<BloodGroup, BloodGroup, Filter, Result<BloodGroup>>, IBloodGroupService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the BloodGroupService
        /// </summary>
        /// <param name="bloodGroupRepository"></param>
        /// <param name="callerService"></param>
        public BloodGroupService(IRepository<BloodGroup, TenantContext> bloodGroupRepository, ICallerService callerService)
            : base(bloodGroupRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the blood group
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the blood group matching filter</returns>
        public override async Task<Result<BloodGroup>> GetListAsync(Filter filter)
        {
            IQueryable<BloodGroup> query = (await GetAll())
                                                .Contains<BloodGroup>(filter, WhereContains)
                                                .Sort<BloodGroup>(filter);

            return new Result<BloodGroup>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<BloodGroup>(filter));
        }

        /// <summary>
        /// Get Blood Group
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<BloodGroup>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.BloodGroup.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter Blood Group
        /// </summary>
        /// <param name="query">IQueryable<BloodGroup></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<BloodGroup> WhereContains(IQueryable<BloodGroup> query, string k)
        {
            return query.Where(x => (
                x.Name!.Contains(k) 
            ));
        }
        #endregion
    }
}
