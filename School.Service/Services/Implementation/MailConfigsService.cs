// <copyright file="MailConfigsService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>03-09-2024</date>
// <summary>Implementation of mail config interface</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Helpers;
using School.Data.Queries;
using School.Data.Results;
using School.DB.Context;
using School.JWT;
using School.Repository;
using School.Tenant.Service.Services.Interface;
using System.Linq;

namespace School.Tenant.Service.Services.Implementation
{
    /// <summary>
    /// Implementation of the mail config interface
    /// </summary>
    public class MailConfigsService : VmService<MailConfigs, MailConfigs, Filter, Result<MailConfigs>>, IMailConfigsService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the MailConfigsService
        /// </summary>
        /// <param name="mailConfigRepository"></param>
        /// <param name="callerService"></param>
        public MailConfigsService(IRepository<MailConfigs, TenantContext> mailConfigRepository, ICallerService callerService)
            : base(mailConfigRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the mail config
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the mail config matching filter</returns>
        public override async Task<Result<MailConfigs>> GetListAsync(Filter filter)
        {
            IQueryable<MailConfigs> query = (await GetAll())
                                                .Contains<MailConfigs>(filter, WhereContains)
                                                .Sort<MailConfigs>(filter);

            return new Result<MailConfigs>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<MailConfigs>(filter));
        }

        /// <summary>
        /// Get Mail config
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<MailConfigs>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.MailConfigs.Where(x => !x.IsDeleted));
            });
        }

        /// <summary>
        /// Filter mail config
        /// </summary>
        /// <param name="query">IQueryable<State></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<MailConfigs> WhereContains(IQueryable<MailConfigs> query, string k)
        {
            return query.Where(x => (
                x.Name!.Contains(k)
            ));
        }
        #endregion

        #region 'Private Function'
        public async Task<Smtp> GetSmtp()
        {
            IQueryable<MailConfigs> configs = await GetAll();

            Smtp smtpConfig = new Smtp
            {
                HostName = configs.FirstOrDefault(c => c.Code == "HST")?.Value,
                Password = configs.FirstOrDefault(c => c.Code == "PWD")?.Value,
                User = configs.FirstOrDefault(c => c.Code == "USR")?.Value,
                Port = configs.FirstOrDefault(c => c.Code == "PRT")?.Value
            };

            return smtpConfig;
        }
        #endregion
    }
}
