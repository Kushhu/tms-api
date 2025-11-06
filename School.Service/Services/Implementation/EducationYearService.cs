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
    /// Implementation of the EducationYear Service
    /// </summary>
    public class EducationYearService : VmService<EducationYear, EducationYear, Filter, Result<EducationYear>>, IEducationYearService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the SchoolService
        /// </summary>
        /// <param name="educationYearRepository"></param>
        /// <param name="callerService"></param>
        public EducationYearService(IRepository<EducationYear, TenantContext> educationYearRepository, ICallerService callerService)
            : base(educationYearRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the Education Years
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the educationYears matching filter</returns>
        public override async Task<Result<EducationYear>> GetListAsync(Filter filter)
        {
            IQueryable<EducationYear> query = (await GetAll())
                                                                .Contains<EducationYear>(filter, WhereContains)
                                                                .Sort<EducationYear>(filter);
            return new Result<EducationYear>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<EducationYear>(filter));
        }

        /// <summary>
        /// Get Education Year
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<EducationYear>> GetAll()
        {
           return await Task.Run(() =>
            {
               return Task.FromResult(_repository.DbContext.EducationYear.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter Education Year
        /// </summary>
        /// <param name="query">IQueryable<EducationYear></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<EducationYear> WhereContains(IQueryable<EducationYear> query, string k)
        {
            return query.Where(x => (x.Name!.Contains(k)));
        }
        #endregion

        #region 'Post'
        /// <summary>
        /// Validate entity before create
        /// </summary>
        /// <param name="model"></param>
        public override void ValidateAdd(EducationYear model)
        {
            base.ValidateAdd(model);

            DateTime startDate = model.StartDate;
            DateTime endDate = model.EndDate;

            // Ensure EndDate is greater than StartDate Or not both should same
            if (endDate <= startDate)
            {
                throw new ValidationException(Message.EndDateNotSmaller);
            }
            CheckForDuplicateAsync(model.Name!, null);
            CheckDefaultEducation(model, null).Wait();
            CheckDateOverLap(model, null).Wait();
        }
        #endregion

        #region 'Put'
        /// <summary>
        /// Validate entity before update
        /// </summary>
        /// <param name="model"></param>
        public override void ValidateUpdate(EducationYear model)
        {
            base.ValidateUpdate(model); 
        }

        /// <summary>
        /// Pre Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PreUpdateOperations(EducationYear entity, EducationYear model)
        {
            await base.PreUpdateOperations(entity, model);
            CheckForDuplicateAsync(model.Name!, entity.Uid);
            CheckDefaultEducation(model, entity.Uid).Wait();
            CheckDateOverLap(model, entity.Uid).Wait();
        }
        #endregion

        #region 'Private Function'
        /// <summary>
        /// Validation for duplicate name
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        private void CheckForDuplicateAsync(string name, Guid? uid)
        {
            EducationYear? educationYear = _repository.DbContext.EducationYear.Where(f => !f.IsDeleted && f.Name!.Equals(name) && f.TenantId.Equals(_callerService.TenantId) && (!uid.HasValue || f.Uid != uid.Value)).FirstOrDefault();
            if (educationYear != null)
            {
                throw new ValidationException(Message.DuplicateDataCode);
            }
        }

        /// <summary>
        /// Validation for default education should only one
        /// </summary>
        /// <param name="model"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        private async Task CheckDefaultEducation(EducationYear model, Guid? uid)
        {
            EducationYear? isDefaultEducationYear = await _repository.DbContext.EducationYear
                                                    .FirstOrDefaultAsync(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId) && x.IsDefault
                                                    && model.IsDefault && (uid == null || x.Uid != uid));
            if (isDefaultEducationYear != null)
            {
                throw new ValidationException(Message.DuplicateDefaultEducationYear);
            }
        }

        /// <summary>
        /// Validation for default education should not overlap other education years
        /// </summary>
        /// <param name="model"></param>
        /// <param name="uid"></param>
        /// <returns></returns>

        private async Task CheckDateOverLap(EducationYear model, Guid? uid)
        {
            EducationYear? educationYear = await _repository.DbContext.EducationYear
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)
                    && (uid == null || x.Uid != uid)
                    && ((model.StartDate >= x.StartDate && model.StartDate <= x.EndDate) ||
                        (model.EndDate >= x.StartDate && model.EndDate <= x.EndDate) ||
                        (model.StartDate <= x.StartDate && model.EndDate >= x.EndDate)));
            if (educationYear != null)
            {
                string overlapDetail = "";
                if (model.StartDate >= educationYear.StartDate && model.StartDate <= educationYear.EndDate)
                {
                    overlapDetail = Message.DuplicateOverlapStartDate;
                }
                if (model.EndDate >= educationYear.StartDate && model.EndDate <= educationYear.EndDate)
                {
                    overlapDetail = Message.DuplicateOverlapEndDate;
                }
                if (model.StartDate >= educationYear.StartDate && model.EndDate <= educationYear.EndDate)
                {
                    overlapDetail = Message.DuplicateOverlapDates;
                }
                throw new ValidationException(overlapDetail);
            }
        }
        #endregion
    }
}
