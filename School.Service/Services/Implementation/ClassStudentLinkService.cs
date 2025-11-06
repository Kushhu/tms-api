// <copyright file="ClassStudentLinkService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>13-06-2024</date>
// <summary>Implementation of class student link operation</summary>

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
    /// Implementation of the Class Student Link Service
    /// </summary>
    public class ClassStudentLinkService : VmService<ClassStudentLink, ClassStudentLink, Filter, Result<ClassStudentLink>>, IClassStudentLinkService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the ClassStudentLinkService
        /// </summary>
        /// <param name="classStudentLinkRepository"></param>
        /// <param name="callerService"></param>
        public ClassStudentLinkService(IRepository<ClassStudentLink, TenantContext> classStudentLinkRepository, ICallerService callerService)
            : base(classStudentLinkRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the class student link
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the class student link matching filter</returns>
        public override async Task<Result<ClassStudentLink>> GetListAsync(Filter filter)
        {
            IQueryable<ClassStudentLink> query = (await GetAll())
                                                .Contains<ClassStudentLink>(filter, WhereContains)
                                                .Sort<ClassStudentLink>(filter);

            return new Result<ClassStudentLink>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<ClassStudentLink>(filter));
        }

        /// <summary>
        /// Get Class Student Link
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<ClassStudentLink>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.ClassStudentLink.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter Class Student Link
        /// </summary>
        /// <param name="query">IQueryable<ClassStudentLink></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<ClassStudentLink> WhereContains(IQueryable<ClassStudentLink> query, string k)
        {
            return query.Where(x => (
                x.FeeDuration!.Contains(k)
            ));
        }
        #endregion

        #region 'Post'
        /// <summary>
        /// Add bulk student in class
        /// </summary>
        /// <param name="studentList">studentList<ClassStudentLink></param>
        /// <returns>Add list of student in class</returns>
        public async Task<Response<List<ClassStudentLink>>> BulkInsert(IEnumerable<ClassStudentLink> studentList)
        {
            if (studentList == null || !studentList.Any())
            {
                throw new ArgumentNullException(Message.StudentDataNotNull);
            }
            await _repository.DbContext.Set<ClassStudentLink>().AddRangeAsync(studentList);
            await _repository.DbContext.SaveChangesAsync();

            return new Response<List<ClassStudentLink>>(Status.Succeeded, System.Net.HttpStatusCode.OK, studentList.ToList());
        }
        #endregion

        #region 'Helper function'
        /// <summary>
        /// Get class student link data with current education year
        /// </summary>
        /// <param name="studentId"><Guid></param>
        /// <param name="educationId"><Guid></param>
        /// <returns>one record that student link with current education year</returns>
        public async Task<ClassStudentLink> FindStudentById(Guid studentId, Guid educationId)
        {
            ClassStudentLink classStudentLink = ((await GetAllAsync())
                .FirstOrDefault(s => s.EducationYearId == educationId && s.StudentId == studentId)) ?? new ClassStudentLink();

            return classStudentLink;
        }
        #endregion
    }
}
