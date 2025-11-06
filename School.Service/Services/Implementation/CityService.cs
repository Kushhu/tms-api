// <copyright file="CityServise.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>30-06-2024</date>
// <summary>Implementation of city interface</summary>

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
    /// Implementation of the city interface
    /// </summary>
    public class CityService : VmService<City, City, Filter, Result<City>>, ICityService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the CityServise
        /// </summary>
        /// <param name="cityRepository"></param>
        /// <param name="callerService"></param>
        public CityService(IRepository<City, TenantContext> cityRepository, ICallerService callerService)
            : base(cityRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the city
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the city matching filter</returns>
        public override async Task<Result<City>> GetListAsync(Filter filter)
        {
            IQueryable<City> query = (await GetAll())
                                                .Contains<City>(filter, WhereContains)
                                                .Sort<City>(filter);

            return new Result<City>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<City>(filter));
        }

        /// <summary>
        /// Get City
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<City>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.City.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter city
        /// </summary>
        /// <param name="query">IQueryable<City></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<City> WhereContains(IQueryable<City> query, string k)
        {
            return query.Where(x => (
                x.Name!.Contains(k)
            ));
        }
        #endregion
    }
}
