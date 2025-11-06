// <copyright file="EmployeeBankDetailService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>13-06-2024</date>
// <summary>Implementation of employee bank detail operation</summary>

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
    /// Implementation of the Employee Bank Detail Service
    /// </summary>
    public class EmployeeBankDetailService : VmService<EmployeeBankDetail, EmployeeBankDetail, Filter, Result<EmployeeBankDetail>>, IEmployeeBankDetailService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the EmployeeBankDetailService
        /// </summary>
        /// <param name="employeeBankDetailRepository"></param>
        /// <param name="callerService"></param>
        public EmployeeBankDetailService(IRepository<EmployeeBankDetail, TenantContext> employeeBankDetailRepository, ICallerService callerService)
            : base(employeeBankDetailRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the employee bank detail
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the employee bank detail matching filter</returns>
        public override async Task<Result<EmployeeBankDetail>> GetListAsync(Filter filter)
        {
            IQueryable<EmployeeBankDetail> query = (await GetAll())
                                                .Contains<EmployeeBankDetail>(filter, WhereContains)
                                                .Sort<EmployeeBankDetail>(filter);

            return new Result<EmployeeBankDetail>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<EmployeeBankDetail>(filter));
        }

        /// <summary>
        /// Get Employee Bank Detail
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<EmployeeBankDetail>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.EmployeeBankDetail.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter Employee Bank Detail
        /// </summary>
        /// <param name="query">IQueryable<EmployeeBankDetail></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<EmployeeBankDetail> WhereContains(IQueryable<EmployeeBankDetail> query, string k)
        {
            return query.Where(x => (
                x.BankName!.Contains(k) ||
                x.AccountNumber!.Contains(k) ||
                x.Ifsc!.Contains(k) ||
                x.Address!.Contains(k) ||
                x.BranchName!.Contains(k) ||
                x.BranchCode!.Contains(k)
            ));
        }

        /// <summary>
        /// Get Employee Bank Detail
        /// </summary>
        /// <param name="employeeId">EmployeeId<EmployeeBankDetail></param>
        /// <returns>List of employee bank detail</returns>
        public async Task<Response<List<EmployeeBankDetail>>> GetBankDetailById(Guid employeeId)
        {
            if (employeeId == Guid.Empty)
            {
                return new Response<List<EmployeeBankDetail>>(Status.Failed, System.Net.HttpStatusCode.BadRequest, Message.SomethingWentWrong);
            }

            List<EmployeeBankDetail> employeeBankDetail = await _repository.DbContext.EmployeeBankDetail
                                        .Where(e => e.EmployeeId == employeeId && !e.IsDeleted)
                                        .ToListAsync();

            return new Response<List<EmployeeBankDetail>>(Status.Succeeded, System.Net.HttpStatusCode.OK, employeeBankDetail);
        }
        #endregion
    }
}
