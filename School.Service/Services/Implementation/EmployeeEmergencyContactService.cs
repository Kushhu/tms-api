// <copyright file="EmployeeEmergencyContactService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>13-06-2024</date>
// <summary>Implementation of employee emergency contact operation</summary>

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
    /// Implementation of the Employee Emergency Contact Service
    /// </summary>
    public class EmployeeEmergencyContactService : VmService<EmployeeEmergencyContact, EmployeeEmergencyContact, Filter, Result<EmployeeEmergencyContact>>, IEmployeeEmergencyContactService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the EmployeeEmergencyContactService
        /// </summary>
        /// <param name="employeeEmergencyContactRepository"></param>
        /// <param name="callerService"></param>
        public EmployeeEmergencyContactService(IRepository<EmployeeEmergencyContact, TenantContext> employeeEmergencyContactRepository, ICallerService callerService)
            : base(employeeEmergencyContactRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the employee emergency contact
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the employee emergency contact matching filter</returns>
        public override async Task<Result<EmployeeEmergencyContact>> GetListAsync(Filter filter)
        {
            IQueryable<EmployeeEmergencyContact> query = (await GetAll())
                                                .Contains<EmployeeEmergencyContact>(filter, WhereContains)
                                                .Sort<EmployeeEmergencyContact>(filter);

            return new Result<EmployeeEmergencyContact>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<EmployeeEmergencyContact>(filter));
        }

        /// <summary>
        /// Get Employee Emergency Contact
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<EmployeeEmergencyContact>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.EmployeeEmergencyContact.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter Employee Emergency Contact
        /// </summary>
        /// <param name="query">IQueryable<EmployeeEmergencyContact></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<EmployeeEmergencyContact> WhereContains(IQueryable<EmployeeEmergencyContact> query, string k)
        {
            return query.Where(x => (
                x.Name!.Contains(k) ||
                x.Contact!.Contains(k) ||
                x.Email!.Contains(k)
            ));
        }
        #endregion
    }
}
