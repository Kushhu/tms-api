// <copyright file="SectionService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>27-07-2024</date>
// <summary>Implementation of section interface</summary>

using School.Data.Constants;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Queries;
using School.Data.Results;
using School.DB.Context;
using School.JWT;
using School.Repository;
using School.Tenant.Service.Services.Interface;
using System.ComponentModel.DataAnnotations;

namespace School.Tenant.Service.Services.Implementation
{
    /// <summary>
    /// Implementation of the division interface
    /// </summary>
    public class SectionService : VmService<Section, Section, Filter, Result<Section>>, ISectionService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the SectionService
        /// </summary>
        /// <param name="sectionRepository"></param>
        /// <param name="callerService"></param>
        public SectionService(IRepository<Section, TenantContext> sectionRepository, ICallerService callerService)
            : base(sectionRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the section
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the section matching filter</returns>
        public override async Task<Result<Section>> GetListAsync(Filter filter)
        {
            IQueryable<Section> query = (await GetAll())
                                                .Contains<Section>(filter, WhereContains)
                                                .Sort<Section>(filter);

            return new Result<Section>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<Section>(filter));
        }

        /// <summary>
        /// Get Division
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<Section>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.Section.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter Section
        /// </summary>
        /// <param name="query">IQueryable<FeeMode></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<Section> WhereContains(IQueryable<Section> query, string k)
        {
            return query.Where(x => (
                x.Name!.Contains(k)
            ));
        }
        #endregion

        #region 'Add'
        /// <summary>
        /// Validate entity before create
        /// </summary>
        /// <param name="model"></param>
        public override void ValidateAdd(Section model)
        {
            base.ValidateAdd(model);
            CheckSectionName(model.Name);
            CheckForDuplicateSectionAsync(model.Name!, null);
        }
        #endregion

        #region 'Update'
        /// <summary>
        /// Pre Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PreUpdateOperations(Section entity, Section model)
        {
            await base.PreUpdateOperations(entity, model);
            CheckSectionName(model.Name);
            CheckForDuplicateSectionAsync(model.Name!, entity.Uid);
        }
        #endregion

        #region 'Private Function'
        /// <summary>
        /// Validation for duplicate name
        /// </summary>
        /// <param name="name"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        private void CheckForDuplicateSectionAsync(string name, Guid? uid)
        {
            Section? section = _repository.DbContext.Section.Where(f => !f.IsDeleted && f.Name!.Equals(name) && f.TenantId.Equals(_callerService.TenantId) && (!uid.HasValue || f.Uid != uid.Value)).FirstOrDefault();
            if (section != null)
            {
                throw new ValidationException(Message.DuplicateSection);
            }
        }

        /// <summary>
        /// Validation for null value
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        private void CheckSectionName(string? name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ValidationException(Message.SectionNameNotNull);
            }
        }
        #endregion
    }
}
