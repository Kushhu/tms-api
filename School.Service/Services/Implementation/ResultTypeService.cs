// <copyright file="ResultTypeService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Prerak</author>
// <date>25-11-2024</date>
// <summary>Implementation of Result type interface</summary>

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
    public class ResultTypeService :VmService<ResultType , ResultType, Filter,Result<ResultType>>, IResultTypeService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the ResultTypeService
        /// </summary>
        /// <param name="resultTypeRepository"></param>
        /// <param name="callerService"></param>
        public ResultTypeService(IRepository<ResultType, TenantContext> resultTypeRepository, ICallerService callerService)
            : base(resultTypeRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the Result type
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the result type matching filter</returns>
        public override async Task<Result<ResultType>> GetListAsync(Filter filter)
        {
            IQueryable<ResultType> query = (await GetAll())
                                                .Contains<ResultType>(filter, WhereContains)
                                                .Sort<ResultType>(filter);

            return new Result<ResultType>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<ResultType>(filter));
        }

        /// <summary>
        /// Get Result type
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<ResultType>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.ResultType.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter gender
        /// </summary>
        /// <param name="query">IQueryable<ResultType></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<ResultType> WhereContains(IQueryable<ResultType> query, string k)
        {
            return query.Where(x => (
                x.Name!.Contains(k)
            ));
        }
        #endregion

    }
}
