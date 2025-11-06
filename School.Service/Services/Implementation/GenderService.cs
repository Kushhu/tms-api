// <copyright file="GenderService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>04-07-2024</date>
// <summary>Implementation of gender interface</summary>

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
    /// Implementation of the gender interface
    /// </summary>
    public class GenderService : VmService<Gender, Gender, Filter, Result<Gender>>, IGenderService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the GenderService
        /// </summary>
        /// <param name="genderRepository"></param>
        /// <param name="callerService"></param>
        public GenderService(IRepository<Gender, TenantContext> genderRepository, ICallerService callerService)
            : base(genderRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the gender
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the gender matching filter</returns>
        public override async Task<Result<Gender>> GetListAsync(Filter filter)
        {
            IQueryable<Gender> query = (await GetAll())
                                                .Contains<Gender>(filter, WhereContains)
                                                .Sort<Gender>(filter);

            return new Result<Gender>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<Gender>(filter));
        }

        /// <summary>
        /// Get Gender
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<Gender>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.Gender.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter gender
        /// </summary>
        /// <param name="query">IQueryable<Gender></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<Gender> WhereContains(IQueryable<Gender> query, string k)
        {
            return query.Where(x => (
                x.Name!.Contains(k)
            ));
        }
        #endregion
    }
}
