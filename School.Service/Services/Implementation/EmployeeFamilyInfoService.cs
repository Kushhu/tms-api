// <copyright file="EmployeeFamilyInfoService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>13-06-2024</date>
// <summary>Implementation of employee family info operation</summary>

using Microsoft.EntityFrameworkCore;
using School.Data.Constants;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Queries;
using School.Data.Responses;
using School.Data.Results;
using School.DB.Context;
using School.JWT;
using School.Repository;
using School.Tenant.Service.Services.Interface;

namespace School.Tenant.Service.Services.Implementation
{
    /// <summary>
    /// Implementation of the Employee Family Service
    /// </summary>
    public class EmployeeFamilyInfoService : VmService<EmployeeFamilyInfo, EmployeeFamilyInfo, Filter, Result<EmployeeFamilyInfo>>, IEmployeeFamilyInfoService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the EmployeeFamilyInfoService
        /// </summary>
        /// <param name="employeeFamilyInfoRepository"></param>
        /// <param name="callerService"></param>
        public EmployeeFamilyInfoService(IRepository<EmployeeFamilyInfo, TenantContext> employeeFamilyInfoRepository, ICallerService callerService)
            : base(employeeFamilyInfoRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the employee family info
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the employee family info matching filter</returns>
        public override async Task<Result<EmployeeFamilyInfo>> GetListAsync(Filter filter)
        {
            IQueryable<EmployeeFamilyInfo> query = (await GetAll())
                                                .Contains<EmployeeFamilyInfo>(filter, WhereContains)
                                                .Sort<EmployeeFamilyInfo>(filter);

            return new Result<EmployeeFamilyInfo>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<EmployeeFamilyInfo>(filter));
        }

        /// <summary>
        /// Get Employee Family Info
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<EmployeeFamilyInfo>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.EmployeeFamilyInfo.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter Employee Family Info
        /// </summary>
        /// <param name="query">IQueryable<EmployeeFamilyInfo></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<EmployeeFamilyInfo> WhereContains(IQueryable<EmployeeFamilyInfo> query, string k)
        {
            return query.Where(x => (
                x.Name!.Contains(k) ||
                x.Education!.Contains(k) ||
                x.ContactNumber!.Contains(k)
            ));
        }

        /// <summary>
        /// Get Employee Family Detail
        /// </summary>
        /// <param name="employeeId">EmployeeId<EmployeeFamilyInfo></param>
        /// <returns>List of employee bank detail</returns>
        public async Task<Response<List<EmployeeFamilyInfo>>> GetFamilyById(Guid employeeId)
        {
            if (employeeId == Guid.Empty)
            {
                return new Response<List<EmployeeFamilyInfo>>(Status.Failed, System.Net.HttpStatusCode.BadRequest, Message.SomethingWentWrong);
            }

            List<EmployeeFamilyInfo> employeeFamilyInfo = await _repository.DbContext.EmployeeFamilyInfo
                                        .Where(e => e.EmployeeId == employeeId && !e.IsDeleted)
                                        .ToListAsync();

            return new Response<List<EmployeeFamilyInfo>>(Status.Succeeded, System.Net.HttpStatusCode.OK, employeeFamilyInfo);
        }
        #endregion
    }
}
