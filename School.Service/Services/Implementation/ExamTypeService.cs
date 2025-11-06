// <copyright file="ExamTypeService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2025 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>31-03-2025</date>
// <summary>Implementation of exam type interface</summary>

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
    /// Implementation of the exam type interface
    /// </summary>
    public class ExamTypeService : VmService<ExamType, ExamType, Filter, Result<ExamType>>, IExamTypeService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the ExamTypeService
        /// </summary>
        /// <param name="examTypeRepository"></param>
        /// <param name="callerService"></param>
        public ExamTypeService(IRepository<ExamType, TenantContext> examTypeRepository, ICallerService callerService)
            : base(examTypeRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the exam type
        /// </summary>
        /// <param name="filter">Object of the filter exam type</param>
        /// <returns>List of the exm type matching filter</returns>
        public override async Task<Result<ExamType>> GetListAsync(Filter filter)
        {
            IQueryable<ExamType> query = (await GetAll())
                                                .Contains<ExamType>(filter, WhereContains)
                                                .Sort<ExamType>(filter);

            return new Result<ExamType>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<ExamType>(filter));
        }

        /// <summary>
        /// Get Exam Type
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<ExamType>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.ExamType.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter exam type
        /// </summary>
        /// <param name="query">IQueryable<ExamType></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<ExamType> WhereContains(IQueryable<ExamType> query, string k)
        {
            return query.Where(x => (
                x.Name!.Contains(k)
            ));
        }
        #endregion
    }
}
