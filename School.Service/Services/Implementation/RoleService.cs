// <copyright file="RoleService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>10-10-2024</date>
// <summary>Implementation of role interface</summary>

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
    /// Implementation of the role interface
    /// </summary>
    public class RoleService : VmService<Role, Role, Filter, Result<Role>>, IRoleService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the RoleService
        /// </summary>
        /// <param name="roleRepository"></param>
        /// <param name="callerService"></param>
        public RoleService(IRepository<Role, TenantContext> roleRepository, ICallerService callerService)
            : base(roleRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the role
        /// </summary>
        /// <param name="filter">Object of the filter role</param>
        /// <returns>List of the role matching filter</returns>
        public override async Task<Result<Role>> GetListAsync(Filter filter)
        {
            IQueryable<Role> query = (await GetAll())
                                                .Contains<Role>(filter, WhereContains)
                                                .Sort<Role>(filter);

            return new Result<Role>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<Role>(filter));
        }

        /// <summary>
        /// Get Role
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<Role>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.Role.Where(x => !x.IsDeleted));
            });
        }

        /// <summary>
        /// Filter role
        /// </summary>
        /// <param name="query">IQueryable<Role></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<Role> WhereContains(IQueryable<Role> query, string k)
        {
            return query.Where(x => (
                x.RoleName!.Contains(k)
            ));
        }
        #endregion
    }
}
