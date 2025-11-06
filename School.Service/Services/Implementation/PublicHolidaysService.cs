// <copyright file="PublicHolidaysService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>10-09-2024</date>
// <summary>Implementation of public holiday interface</summary>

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
    /// Implementation of the holiday interface
    /// </summary>
    public class PublicHolidaysService : VmService<PublicHolidays, PublicHolidays, Filter, Result<PublicHolidays>>, IPublicHolidaysService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the public holiday service
        /// </summary>
        /// <param name="publicHolidayRepository"></param>
        /// <param name="callerService"></param>
        public PublicHolidaysService(IRepository<PublicHolidays, TenantContext> publicHolidayRepository, ICallerService callerService)
            : base(publicHolidayRepository, callerService)
        {
        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the public holiday
        /// </summary>
        /// <param name="filter">Object of the filter holiday</param>
        /// <returns>List of the holiday matching filter</returns>
        public override async Task<Result<PublicHolidays>> GetListAsync(Filter filter)
        {
            IQueryable<PublicHolidays> query = (await GetAll())
                                                .Contains<PublicHolidays>(filter, WhereContains)
                                                .Sort<PublicHolidays>(filter);

            return new Result<PublicHolidays>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<PublicHolidays>(filter));
        }

        /// <summary>
        /// Get Holiday
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<PublicHolidays>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.PublicHolidays.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter Holiday
        /// </summary>
        /// <param name="query">IQueryable<FeeMode></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<PublicHolidays> WhereContains(IQueryable<PublicHolidays> query, string k)
        {
            return query.Where(x => (
                x.Title!.Contains(k)
            ));
        }
        #endregion

        #region 'Add'
        /// <summary>
        /// Validate entity before create
        /// </summary>
        /// <param name="model"></param>
        public override void ValidateAdd(PublicHolidays model)
        {
            base.ValidateAdd(model);
            CheckForDuplicateHolidayAsync(model.Title!, null);
        }
        #endregion

        #region 'Update'
        /// <summary>
        /// Pre Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PreUpdateOperations(PublicHolidays entity, PublicHolidays model)
        {
            await base.PreUpdateOperations(entity, model);
            CheckForDuplicateHolidayAsync(model.Title!, entity.Uid);
        }
        #endregion

        #region 'Private Function'
        /// <summary>
        /// Validation for duplicate name
        /// </summary>
        /// <param name="name"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        private void CheckForDuplicateHolidayAsync(string title, Guid? uid)
        {         
            PublicHolidays? holiday = _repository.DbContext.PublicHolidays.Where(f => !f.IsDeleted && f.Title!.Equals(title) && f.TenantId.Equals(_callerService.TenantId) && (!uid.HasValue || f.Uid != uid.Value)).FirstOrDefault();
            if (holiday != null)
            {
                throw new ValidationException(Message.DuplicateHoliday);
            }
        }

        #endregion
    }
}
