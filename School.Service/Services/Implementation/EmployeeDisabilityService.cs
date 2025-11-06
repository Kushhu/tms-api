// <copyright file="EmployeeDisabilityService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Prerak</author>
// <date>20-09-2024</date>
// <summary>Employee disability service class</summary>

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
    public class EmployeeDisabilityService : VmService<EmployeeDisability, EmployeeDisability, Filter, Result<EmployeeDisability>>, IEmployeeDisabilityService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the EmployeeDisabilityService
        /// </summary>
        /// <param name="employeeDisabilityRepository"></param>
        /// <param name="callerService"></param>
        public EmployeeDisabilityService(IRepository<EmployeeDisability, TenantContext> employeeDisabilityRepository, ICallerService callerService)
            : base(employeeDisabilityRepository, callerService)
        {

        }
        #endregion


        #region 'Get'
        /// <summary>
        /// Get list of the employee disability
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the employee matching filter</returns>
        public override async Task<Result<EmployeeDisability>> GetListAsync(Filter filter)
        {
            IQueryable<EmployeeDisability> query = (await GetAll())
                                                .Contains<EmployeeDisability>(filter, WhereContains)
                                                .Sort<EmployeeDisability>(filter);

            return new Result<EmployeeDisability>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<EmployeeDisability>(filter));
        }


        /// <summary>
        /// Get Employee Disability
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<EmployeeDisability>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.EmployeeDisability.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }


        /// <summary>
        /// Filter Employee Disability
        /// </summary>
        /// <param name="query">IQueryable<Employee></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<EmployeeDisability> WhereContains(IQueryable<EmployeeDisability> query, string k)
        {
            return query.Where(x => (
                x.Disability!.Contains(k) ||
                x.MajorIllness!.Contains(k) ||
                x.Allergy!.Contains(k) ||
                x.IdentificationMark!.Contains(k) ||
                x.FamilyDoctorName!.Contains(k) ||
                x.FamilyDoctorPhone!.Contains(k)
            ));


        }

        /// <summary>
        /// Get Employee Disability Detail
        /// </summary>
        /// <param name="employeeId">employeeId<employee></param>
        /// <returns>List of employee disability detail</returns>
        public async Task<Response<EmployeeDisability>> GetDisabilityById(Guid employeeId)
        {
            if (employeeId == Guid.Empty)
            {
                return new Response<EmployeeDisability>(Status.Failed, System.Net.HttpStatusCode.BadRequest, Message.SomethingWentWrong);
            }

            EmployeeDisability? employeeDisability = await _repository.DbContext.EmployeeDisability
                                        .Where(e => e.EmployeeId == employeeId && !e.IsDeleted)
                                        .FirstOrDefaultAsync()!;

            return new Response<EmployeeDisability>(Status.Succeeded, System.Net.HttpStatusCode.OK, employeeDisability!);
        }
        #endregion
    }
}