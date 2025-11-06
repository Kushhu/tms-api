// <copyright file="SchoolService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Ruchit</author>
// <date>24-05-2024</date>
// <summary>Base tenant action controller class</summary>

using Microsoft.EntityFrameworkCore;
using School.Data.Constants;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Queries;
using School.Data.Results;
using School.DB.Context;
using School.JWT;
using School.Repository;
using System.ComponentModel.DataAnnotations;

namespace School.Tenant.Service
{
    /// <summary>
    /// Implementation of the Subject Service
    /// </summary>
    public class SubjectService : VmService<Subject, Subject, Filter, Result<Subject>>, ISubjectService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the SchoolService
        /// </summary>
        /// <param name="subjectRepository"></param>
        /// <param name="callerService"></param>
        public SubjectService(IRepository<Subject, TenantContext> subjectRepository, ICallerService callerService)
            : base(subjectRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the Subjects
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the subjects matching filter</returns>
        public override async Task<Result<Subject>> GetListAsync(Filter filter)
        {
            IQueryable<Subject> query = (await GetAll())
                                                                .Contains<Subject>(filter, WhereContains)
                                                                .Sort<Subject>(filter);
            return new Result<Subject>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<Subject>(filter));
        }

        /// <summary>
        /// Get Subject
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<Subject>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.Subject.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter Subject
        /// </summary>
        /// <param name="query">IQueryable<Subject></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<Subject> WhereContains(IQueryable<Subject> query, string k)
        {
            return query.Where(x => (x.Name!.Contains(k)));
        }
        #endregion

        #region 'Add'
        /// <summary>
        /// Validate entity before create
        /// </summary>
        /// <param name="model"></param>
        public override void ValidateAdd(Subject model)
        {
            base.ValidateAdd(model);

            if (string.IsNullOrEmpty(model.Name))
            {
                throw new ValidationException(Message.SubjectNameNotNull);
            }

            Subject? subject = _repository.DbContext.Subject.SingleOrDefaultAsync(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId) && x.Name == model.Name).Result;
            if (subject != null)
            {
                throw new ValidationException(Message.DuplicateSubject);
            }
        }
        #endregion

        #region 'Update'
        /// <summary>
        /// Pre Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PreUpdateOperations(Subject entity, Subject model)
        {
            Subject? subject = await _repository.DbContext.Subject.SingleOrDefaultAsync(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId) && x.Name!.Equals(model.Name) && x.Uid != entity.Uid);
            if (subject != null)
            {
                throw new ValidationException(Message.DuplicateSubject);
            }

            await base.PreUpdateOperations(entity, model);
        }
        #endregion
    }
}
