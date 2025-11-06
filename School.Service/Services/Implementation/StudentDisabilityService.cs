// <copyright file="StudentDisabilityService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Ruchit</author>
// <date>20-06-2024</date>
// <summary>Student disability service class</summary>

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
    /// Implementation of the Student Disability Service
    /// </summary>
    public class StudentDisabilityService : VmService<StudentDisability, StudentDisability, Filter, Result<StudentDisability>>, IStudentDisabilityService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the StudentDisabilityService
        /// </summary>
        /// <param name="studentDisabilityRepository"></param>
        /// <param name="callerService"></param>
        public StudentDisabilityService(IRepository<StudentDisability, TenantContext> studentDisabilityRepository, ICallerService callerService)
            : base(studentDisabilityRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the student disability
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the student matching filter</returns>
        public override async Task<Result<StudentDisability>> GetListAsync(Filter filter)
        {
            IQueryable<StudentDisability> query = (await GetAll())
                                                .Contains<StudentDisability>(filter, WhereContains)
                                                .Sort<StudentDisability>(filter);

            return new Result<StudentDisability>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<StudentDisability>(filter));
        }

        /// <summary>
        /// Get Student Disability
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<StudentDisability>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.StudentDisability.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter Student Disability
        /// </summary>
        /// <param name="query">IQueryable<Student></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<StudentDisability> WhereContains(IQueryable<StudentDisability> query, string k)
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
        /// Get Student Disability Detail
        /// </summary>
        /// <param name="studentId">studentId<Student></param>
        /// <returns>List of student disability detail</returns>
        public async Task<Response<StudentDisability>> GetDisabilityById(Guid studentId)
        {
            if (studentId == Guid.Empty)
            {
                return new Response<StudentDisability>(Status.Failed, System.Net.HttpStatusCode.BadRequest, Message.SomethingWentWrong);
            }

            StudentDisability? studentDisability = await _repository.DbContext.StudentDisability
                                        .Where(e => e.StudentId == studentId && !e.IsDeleted)
                                        .FirstOrDefaultAsync()!;

            return new Response<StudentDisability>(Status.Succeeded, System.Net.HttpStatusCode.OK, studentDisability!);
        }
        #endregion
    }
}
