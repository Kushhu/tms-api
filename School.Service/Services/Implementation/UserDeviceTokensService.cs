// <copyright file="UserDeviceTokensService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>03-01-2024</date>
// <summary>Implementation of user device token interface</summary>

using Microsoft.EntityFrameworkCore.Metadata.Internal;
using School.Data.Constants;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Helpers;
using School.Data.Queries;
using School.Data.Responses;
using School.Data.Results;
using School.DB.Context;
using School.JWT;
using School.Repository;
using School.Tenant.Service.Services.Interface;
using System.ComponentModel.DataAnnotations;

namespace School.Tenant.Service.Services.Implementation
{
    /// <summary>
    /// Implementation of the user token interface
    /// </summary>
    public class UserDeviceTokensService : VmService<UserDeviceTokens, UserDeviceTokens, Filter, Result<UserDeviceTokens>>, IUserDeviceTokensService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the UserDeviceTokensService
        /// </summary>
        /// <param name="userDeviceTokenRepository"></param>
        /// <param name="callerService"></param>
        public UserDeviceTokensService(IRepository<UserDeviceTokens, TenantContext> userDeviceTokenRepository, ICallerService callerService)
            : base(userDeviceTokenRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the user token
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the tokens matching filter</returns>
        public override async Task<Result<UserDeviceTokens>> GetListAsync(Filter filter)
        {
            IQueryable<UserDeviceTokens> query = (await GetAll())
                                                .Contains<UserDeviceTokens>(filter, WhereContains)
                                                .Sort<UserDeviceTokens>(filter);

            return new Result<UserDeviceTokens>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<UserDeviceTokens>(filter));
        }

        /// <summary>
        /// Get User wise tokens
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<UserDeviceTokens>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.UserDeviceTokens.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter token
        /// </summary>
        /// <param name="query">IQueryable<UserDeviceTokens></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<UserDeviceTokens> WhereContains(IQueryable<UserDeviceTokens> query, string k)
        {
            return query.Where(x => (
                x.DeviceToken!.Contains(k)
            ));
        }
        #endregion

        #region 'Add'
        /// <summary>
        /// Validate entity before create
        /// </summary>
        /// <param name="model"></param>
        public override void ValidateAdd(UserDeviceTokens model)
        {
            base.ValidateAdd(model);
        }

        public override async Task PreAddOperations(UserDeviceTokens entity, UserDeviceTokens model)
        {
            entity.UserId = _callerService.UserUid;
            await CheckAndDeleteDuplicateToken(entity);
            await base.PreAddOperations(entity, model);
        }
        #endregion

        #region 'Delete'
        /// <summary>
        /// Delete existing device token
        /// </summary>
        /// <param name="token">User Device Token</param>
        /// <returns></returns>
        public async Task<Response<UserDeviceTokens>> DeleteUserDeviceToken(string token)
        {
            UserDeviceTokens? deleteToken = (await GetAllAsync()).Where(t => t.DeviceToken.Equals(token) && t.TenantId.Equals(_callerService.TenantId)).FirstOrDefault();
            if (deleteToken == null)
            {
                return new Response<UserDeviceTokens>(Status.Succeeded, System.Net.HttpStatusCode.OK, (UserDeviceTokens?)null);
            }
            await UpdateToken(deleteToken);
            return new Response<UserDeviceTokens>(Status.Succeeded, System.Net.HttpStatusCode.OK, deleteToken);
        }
        #endregion

        #region 'Private Function'
        /// <summary>
        /// Checks for duplicate device tokens for the same user and deletes the existing one if found.
        /// </summary>
        /// <param name="userDeviceTokens">The new device token to check.</param>
        private async Task CheckAndDeleteDuplicateToken(UserDeviceTokens userDeviceTokens)
        {
            UserDeviceTokens? userDeviceToken = (await GetAllAsync()).Where(dt => !dt.IsDeleted && dt.TenantId.Equals(_callerService.TenantId)
                                                                                                && dt.DeviceToken.Equals(userDeviceTokens.DeviceToken)
                                                                                                && dt.UserId.Equals(userDeviceTokens.UserId)
                                                                                                && (dt.DeviceId != null && userDeviceTokens.DeviceId != null ? dt.DeviceId.Equals(userDeviceTokens.DeviceId) : true))
                                                                                                .FirstOrDefault();

            if(userDeviceToken != null)
            {
                await UpdateToken(userDeviceToken);
            }

            await Task.CompletedTask;
        }

        /// <summary>
        /// Marks an existing user device token as deleted.
        /// </summary>
        /// <param name="userDeviceToken">The device token data to update.</param>
        private async Task UpdateToken(UserDeviceTokens userDeviceToken)
        {
            userDeviceToken.IsDeleted = true;
            userDeviceToken.DeletedOn = Utility.GetCurrentDateTime();
            userDeviceToken.UpdatedOn = Utility.GetCurrentDateTime();
            userDeviceToken.UpdatedBy = _callerService.UserUid;

            await UpdateAsync(userDeviceToken);

            await Task.CompletedTask;
        }
        #endregion
    }
}
