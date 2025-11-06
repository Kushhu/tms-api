﻿// <copyright file="PayConfigService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Kushagra</author>
// <date>08-10-2024</date>
// <summary>pay configs service implementation </summary>

using School.Core.Extention;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Helpers;
using School.Data.Queries;
using School.Data.Results;
using School.Data.ViewModels;
using School.DB.Context;
using School.JWT;
using School.Repository;

namespace School.Tenant.Service
{
    /// <summary>
    /// Implementation of the PayConfig Service
    /// </summary>
    public class PayConfigService : VmService<PayConfig, PayConfigVm, Filter, Result<PayConfig>>, IPayConfigService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the pay configs Service
        /// </summary>
        /// <param name="payConfigRepository"></param>
        /// <param name="callerService"></param>
        public PayConfigService(IRepository<PayConfig, TenantContext> payConfigRepository, ICallerService callerService)
            : base(payConfigRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the pay configs
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the configs key matching filter</returns>
        public override async Task<Result<PayConfig>> GetListAsync(Filter filter)
        {
            IQueryable<PayConfig> query = (await GetAll())
                                                                .Contains<PayConfig>(filter, WhereContains)
                                                                .Sort<PayConfig>(filter);
            return new Result<PayConfig>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<PayConfig>(filter));
        }

        /// <summary>
        /// Get pay configs
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<PayConfig>> GetAll()
        {
            return await Task.Run(() =>
             {
                 return Task.FromResult(_repository.DbContext.PayConfig.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
             });
        }

        /// <summary>
        /// Filter Pay Config 
        /// </summary>
        /// <param name="query">IQueryable<PayConfig></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<PayConfig> WhereContains(IQueryable<PayConfig> query, string k)
        {
            return query.Where(x => (x.Key!.Contains(k)));
        }
        #endregion

        #region 'Put'
        public override async Task<Result<PayConfig>> UpdateAsync(PayConfigVm model, Guid id)
        {
            await UpsertPayConfigServices(model);
            return new Result<PayConfig>(new PayConfig());
        }
        #endregion

        private async Task UpsertPayConfigServices(PayConfigVm model)
        {

            if (model.Configs == null || !model.Configs.Any())
            {
                await Task.CompletedTask;
                return;
            }

            await PayConfigToBeAdded(model);
            await PayConfigToBeUpdated(model);
            _repository.DbContext.SaveChanges();
        }

        private async Task PayConfigToBeAdded(PayConfigVm model)
        {
            var newServicesToBeAdded = model.Configs!.Where(x => Guid.Empty.Equals(x.Uid));
            _repository.DbContext.PayConfig.AddRange(newServicesToBeAdded);
            await Task.CompletedTask;
        }

        private async Task PayConfigToBeUpdated(PayConfigVm model)
        {
            var existingServicesToBeUpdated = model.Configs!.Where(x => !Guid.Empty.Equals(x.Uid));
            PayConfig payconfig;

            foreach (var item in existingServicesToBeUpdated)
            {
                payconfig = (await _repository.DbContext.PayConfig.FindAsync(item.Uid))!;
                if (payconfig != null)
                {
                    var (updatedEntity, isChanged) = item.CheckChanges(payconfig);

                    if (item.IsDeleted)
                    {
                        payconfig.IsDeleted = true;
                        payconfig.DeletedOn = Utility.GetCurrentDateTime();
                        isChanged = true;
                    }
                    if (isChanged)
                    {
                        payconfig.UpdatedBy = _callerService.UserUid;
                        _repository.DbContext.PayConfig.Update(updatedEntity);
                    }
                }
            }
        }
    }
}
