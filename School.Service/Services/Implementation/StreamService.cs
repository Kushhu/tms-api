// <copyright file="StreamSearvice.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>18-06-2024</date>
// <summary>Implementation of stream operation</summary>

using Microsoft.EntityFrameworkCore;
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
    /// Implementation of the Stream Service
    /// </summary>
    public class StreamService : VmService<Streams, Streams, Filter, Result<Streams>>, IStreamService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the StreamSearvice
        /// </summary>
        /// <param name="streamRepository"></param>
        /// <param name="callerService"></param>
        public StreamService(IRepository<Streams, TenantContext> streamRepository, ICallerService callerService)
            : base(streamRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the stream
        /// </summary>
        /// <param name="filter">Object of the filter stream</param>
        /// <returns>List of the stream matching filter</returns>
        public override async Task<Result<Streams>> GetListAsync(Filter filter)
        {
            IQueryable<Streams> query = (await GetAll())
                                                .Contains<Streams>(filter, WhereContains)
                                                .Sort<Streams>(filter);

            return new Result<Streams>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<Streams>(filter));
        }

        /// <summary>
        /// Get Stream
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<Streams>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.Streams.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter Stream
        /// </summary>
        /// <param name="query">IQueryable<Streams></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<Streams> WhereContains(IQueryable<Streams> query, string k)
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
        public override void ValidateAdd(Streams model)
        {
            base.ValidateAdd(model);
            CheckForDuplicateAsync(model.Name!, null);
        }
        #endregion

        #region 'Update'
        /// <summary>
        /// Pre update option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override void ValidateUpdate(Streams model)
        {
            base.ValidateUpdate(model);
        }

        /// <summary>
        /// Pre Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PreUpdateOperations(Streams entity, Streams model)
        {
            await base.PreUpdateOperations(entity, model);
            CheckForDuplicateAsync(model.Name!, entity.Uid);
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
            Streams? streams = _repository.DbContext.Streams.Where(f => !f.IsDeleted && f.Name!.Equals(name) && f.TenantId.Equals(_callerService.TenantId) && (!uid.HasValue || f.Uid != uid.Value)).FirstOrDefault();
            if (streams != null)
            {
                throw new ValidationException(Message.DuplicateStream);
            }
        }
        #endregion
    }
}
