// <copyright file="UserDetailServise.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Ruchit</author>
// <date>30-06-2024</date>
// <summary>Implementation of user detail interface</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Queries;
using School.Data.Results;
using School.DB.Context;
using School.JWT;
using School.Repository;

namespace School.Tenant.Service
{
    /// <summary>
    /// Implementation of the userDetail interface
    /// </summary>
    public class UserDetailService : VmService<UserDetail, UserDetail, Filter, Result<UserDetail>>, IUserDetailService
    {
        #region 'Services'
        private readonly IRepository<UserDetail, TenantContext> _userDetailRepository;
        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the UserDetailServise
        /// </summary>
        /// <param name="userDetailRepository"></param>
        /// <param name="callerService"></param>
        public UserDetailService(IRepository<UserDetail, TenantContext> userDetailRepository, ICallerService callerService)
            : base(userDetailRepository, callerService)
        {
            _userDetailRepository = userDetailRepository;
        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the userDetail
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the userDetail matching filter</returns>
        public override async Task<Result<UserDetail>> GetListAsync(Filter filter)
        {
            IQueryable<UserDetail> query = (await GetAll())
                                                .Contains<UserDetail>(filter, WhereContains)
                                                .Sort<UserDetail>(filter);

            return new Result<UserDetail>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<UserDetail>(filter));
        }

        /// <summary>
        /// Get UserDetail
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<UserDetail>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.UserDetail.Where(x => !x.IsDeleted));
            });
        }

        /// <summary>
        /// Filter userDetail
        /// </summary>
        /// <param name="query">IQueryable<UserDetail></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<UserDetail> WhereContains(IQueryable<UserDetail> query, string k)
        {
            return query.Where(x => (
                x.FirstName!.Contains(k) ||
                x.LastName!.Contains(k) ||
                x.Email!.Contains(k) ||
                x.Phone!.Contains(k)
            ));
        }
        #endregion
    }
}
