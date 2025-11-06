// <copyright file="StudentGuardianService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>13-06-2024</date>
// <summary>Implementation of student guardian operation</summary>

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
    /// Implementation of the Student Guardian Service
    /// </summary>
    public class StudentGuardianService : VmService<StudentGuardian, StudentGuardian, Filter, Result<StudentGuardian>>, IStudentGuardianService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the StudentGuardianService
        /// </summary>
        /// <param name="studentGuardianRepository"></param>
        /// <param name="callerService"></param>
        public StudentGuardianService(IRepository<StudentGuardian, TenantContext> studentGuardianRepository, ICallerService callerService)
            : base(studentGuardianRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the student guardian
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the student guardian matching filter</returns>
        public override async Task<Result<StudentGuardian>> GetListAsync(Filter filter)
        {
            IQueryable<StudentGuardian> query = (await GetAll())
                                                .Contains<StudentGuardian>(filter, WhereContains)
                                                .Sort<StudentGuardian>(filter);

            return new Result<StudentGuardian>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<StudentGuardian>(filter));
        }

        /// <summary>
        /// Get Student Guardian
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<StudentGuardian>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.StudentGuardian.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter Student Guardian
        /// </summary>
        /// <param name="query">IQueryable<StudentGuardian></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<StudentGuardian> WhereContains(IQueryable<StudentGuardian> query, string k)
        {
            return query.Where(x => (
                x.FirstName!.Contains(k) ||
                x.MiddleName!.Contains(k) ||
                x.LastName!.Contains(k) ||
                x.Email!.Contains(k) ||
                x.Phone!.Contains(k) ||
                x.Occupation!.Contains(k) ||
                x.Education!.Contains(k) ||
                x.Income!.Contains(k) ||
                x.Place!.Contains(k)
            ));
        }
        #endregion
    }
}
