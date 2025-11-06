// <copyright file="StudentPreviousSchoolService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>20-06-2024</date>
// <summary>Implementation of student previus school operation</summary>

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
    /// Implementation of the Student Previus School Service
    /// </summary>
    public class StudentPreviousSchoolService : VmService<StudentPreviousSchool, StudentPreviousSchool, Filter, Result<StudentPreviousSchool>>, IStudentPreviousSchoolService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the StudentPreviousSchoolService
        /// </summary>
        /// <param name="studentPreviusSchoolRepository"></param>
        /// <param name="callerService"></param>
        public StudentPreviousSchoolService(IRepository<StudentPreviousSchool, TenantContext> studentPreviusSchoolRepository, ICallerService callerService)
            : base(studentPreviusSchoolRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the student previus school
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the student previus school matching filter</returns>
        public override async Task<Result<StudentPreviousSchool>> GetListAsync(Filter filter)
        {
            IQueryable<StudentPreviousSchool> query = (await GetAll())
                                                .Contains<StudentPreviousSchool>(filter, WhereContains)
                                                .Sort<StudentPreviousSchool>(filter);

            return new Result<StudentPreviousSchool>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<StudentPreviousSchool>(filter));
        }

        /// <summary>
        /// Get Student
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<StudentPreviousSchool>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.StudentPreviousSchool.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter Student Previous School
        /// </summary>
        /// <param name="query">IQueryable<StudentPreviousSchool></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<StudentPreviousSchool> WhereContains(IQueryable<StudentPreviousSchool> query, string k)
        {
            return query.Where(x => (
                x.School!.Contains(k) ||
                x.City!.Contains(k) ||
                x.State!.Contains(k) ||
                x.Country!.Contains(k) 
            ));
        }

        /// <summary>
        /// Get Student Previous School Detail
        /// </summary>
        /// <param name="studentId">studentId<Student></param>
        /// <returns>List of student previous school detail</returns>
        public async Task<Response<List<StudentPreviousSchool>>> GetPreviousSchoolById(Guid studentId)
        {
            if (studentId == Guid.Empty)
            {
                return new Response<List<StudentPreviousSchool>>(Status.Failed, System.Net.HttpStatusCode.BadRequest, Message.SomethingWentWrong);
            }

            List<StudentPreviousSchool> studentPreviousSchool = await _repository.DbContext.StudentPreviousSchool
                                        .Where(e => e.StudentId == studentId && !e.IsDeleted)
                                        .ToListAsync();

            return new Response<List<StudentPreviousSchool>>(Status.Succeeded, System.Net.HttpStatusCode.OK, studentPreviousSchool);
        }
        #endregion
    }
}
