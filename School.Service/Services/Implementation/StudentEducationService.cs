// <copyright file="StudentEducationService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>13-06-2024</date>
// <summary>Implementation of student education operation</summary>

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
    /// Implementation of the Student Service
    /// </summary>
    public class StudentEducationService : VmService<StudentEducation, StudentEducation, Filter, Result<StudentEducation>>, IStudentEducationService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the StudentEducationService
        /// </summary>
        /// <param name="studentEducationRepository"></param>
        /// <param name="callerService"></param>
        public StudentEducationService(IRepository<StudentEducation, TenantContext> studentEducationRepository, ICallerService callerService)
            : base(studentEducationRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the student education
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the student education matching filter</returns>
        public override async Task<Result<StudentEducation>> GetListAsync(Filter filter)
        {
            IQueryable<StudentEducation> query = (await GetAll())
                                                .Contains<StudentEducation>(filter, WhereContains)
                                                .Sort<StudentEducation>(filter);

            return new Result<StudentEducation>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<StudentEducation>(filter));
        }

        /// <summary>
        /// Get Student Education
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<StudentEducation>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.StudentEducation.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter Student Education
        /// </summary>
        /// <param name="query">IQueryable<StudentEducation></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<StudentEducation> WhereContains(IQueryable<StudentEducation> query, string k)
        {
            return query.Where(x => (
                x.Result!.Contains(k) ||
                x.InstituteName!.Contains(k) 
            ));
        }
        #endregion
    }
}
