// <copyright file="ExamGradeService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2025 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>31-03-2025</date>
// <summary>Implementation of exam grade interface</summary>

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
    /// Implementation of the exam grade interface
    /// </summary>
    public class ExamGradeService : VmService<ExamGrade, ExamGrade, Filter, Result<ExamGrade>>, IExamGradeService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the ExamGradeService
        /// </summary>
        /// <param name="examGradeRepository"></param>
        /// <param name="callerService"></param>
        public ExamGradeService(IRepository<ExamGrade, TenantContext> examGradeRepository, ICallerService callerService)
            : base(examGradeRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the exam grade
        /// </summary>
        /// <param name="filter">Object of the filter</param>
        /// <returns>List of the exm grade matching filter</returns>
        public override async Task<Result<ExamGrade>> GetListAsync(Filter filter)
        {
            IQueryable<ExamGrade> query = (await GetAll())
                                                .Contains<ExamGrade>(filter, WhereContains)
                                                .Sort<ExamGrade>(filter);

            return new Result<ExamGrade>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<ExamGrade>(filter));
        }

        /// <summary>
        /// Get Exam Grade
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<ExamGrade>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.ExamGrade.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter exam grade
        /// </summary>
        /// <param name="query">IQueryable<ExamGrade></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<ExamGrade> WhereContains(IQueryable<ExamGrade> query, string k)
        {
            return query.Where(x => (
                x.Name!.Contains(k)
            ));
        }
        #endregion
    }
}
