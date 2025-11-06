// <copyright file="EmployeeIdentityService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>13-06-2024</date>
// <summary>Implementation of employee identity operation</summary>

using Microsoft.EntityFrameworkCore;
using School.Core.Helper;
using School.Data.Constants;
using School.Data.Entities;
using School.Data.Filters;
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
    /// Implementation of the Employee Identity Service
    /// </summary>
    public class EmployeeIdentityService : VmService<EmployeeIdentity, EmployeeIdentity, Filter, Result<EmployeeIdentity>>, IEmployeeIdentityService
    {
        #region 'Service Initialization'
        /// <summary>
        /// Directory service Instance
        /// </summary>
        private readonly DirectoryService _directoryService = new DirectoryService();
        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the EmployeeIdentityService
        /// </summary>
        /// <param name="employeeIdentityRepository"></param>
        /// <param name="callerService"></param>
        public EmployeeIdentityService(IRepository<EmployeeIdentity, TenantContext> employeeIdentityRepository, ICallerService callerService)
            : base(employeeIdentityRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the employee identity
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the employee identity matching filter</returns>
        public override async Task<Result<EmployeeIdentity>> GetListAsync(Filter filter)
        {
            IQueryable<EmployeeIdentity> query = (await GetAll())
                                                .Contains<EmployeeIdentity>(filter, WhereContains)
                                                .Sort<EmployeeIdentity>(filter);

            return new Result<EmployeeIdentity>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<EmployeeIdentity>(filter));
        }

        /// <summary>
        /// Get Employee Identity
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<EmployeeIdentity>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.EmployeeIdentity.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter Employee Identity
        /// </summary>
        /// <param name="query">IQueryable<EmployeeIdentity></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<EmployeeIdentity> WhereContains(IQueryable<EmployeeIdentity> query, string k)
        {
            return query.Where(x => (
                x.Aadhaar!.Contains(k) ||
                x.PanNumber!.Contains(k) ||
                x.PassportNumber!.Contains(k)
            ));
        }

        /// <summary>
        /// Get Employee Document Detail
        /// </summary>
        /// <param name="employeeId">EmployeeId<EmployeeIdentity></param>
        /// <returns>List of employee document detail</returns>
        public async Task<Response<List<EmployeeIdentity>>> GetDocumentById(Guid employeeId)
        {
            if (employeeId == Guid.Empty)
            {
                return new Response<List<EmployeeIdentity>>(Status.Failed, System.Net.HttpStatusCode.BadRequest, Message.SomethingWentWrong);
            }

            List<EmployeeIdentity> employeeDocomentInfo = await _repository.DbContext.EmployeeIdentity
                                        .Where(e => e.EmployeeId == employeeId && !e.IsDeleted)
                                        .ToListAsync();

            return new Response<List<EmployeeIdentity>>(Status.Succeeded, System.Net.HttpStatusCode.OK, employeeDocomentInfo);
        }
        #endregion

        #region 'Add'
        /// <summary>
        /// Validate entity before create
        /// </summary>
        /// <param name="model"></param>
        public override void ValidateAdd(EmployeeIdentity model)
        {
            base.ValidateAdd(model);

            if ((model.AadhaarFront != null && !FileHelper.IsPdfOrImage(model.AadhaarFront)) 
                || (model.AadhaarBack != null && !FileHelper.IsPdfOrImage(model.AadhaarBack)) 
                || (model.Pan != null && !FileHelper.IsPdfOrImage(model.Pan)))
            {
                throw new ValidationException(Message.InvalidFileTypeError);
            }
        }

        /// <summary>
        /// Post Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PostAddOperations(EmployeeIdentity entity, EmployeeIdentity model)
        {
            await UploadProfilePicture(entity, model);
        }
        #endregion

        #region 'Update'
        /// <summary>
        /// Validate entity before create
        /// </summary>
        /// <param name="model"></param>
        public override void ValidateUpdate(EmployeeIdentity model)
        {
            base.ValidateUpdate(model);
            if ((model.AadhaarFront != null && !FileHelper.IsPdfOrImage(model.AadhaarFront))
                || (model.AadhaarBack != null && !FileHelper.IsPdfOrImage(model.AadhaarBack))
                || (model.Pan != null && !FileHelper.IsPdfOrImage(model.Pan)))
            {
                throw new ValidationException(Message.InvalidFileTypeError);
            }
        }

        /// <summary>
        /// Pre Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PreUpdateOperations(EmployeeIdentity entity, EmployeeIdentity model)
        {
            await base.PreUpdateOperations(entity, model);
            SetDocumentUrl(entity, model);
        }

        /// <summary>
        /// Post Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PostUpdateOperations(EmployeeIdentity entity, EmployeeIdentity model)
        {
            await UploadProfilePicture(entity, model);
        }
        #endregion

        #region Private Functions
        /// <summary>
        /// Upload employee education certificate picture
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task UploadProfilePicture(EmployeeIdentity entity, EmployeeIdentity model)
        {
            if (model.AadhaarFront == null && model.AadhaarBack == null && model.Pan == null)
            {
                await Task.CompletedTask;
                return;
            }

            entity.AadhaarFrontUrl = model.AadhaarFront != null ? await _directoryService.UploadFile(model.AadhaarFront, entity.Uid, Files.EmployeeDocument, Files.EmployeeDocPrefix) : entity.AadhaarFrontUrl;
            entity.AadhaarBackUrl = model.AadhaarBack != null ? await _directoryService.UploadFile(model.AadhaarBack, entity.Uid, Files.EmployeeDocument, Files.EmployeeDocPrefix) : entity.AadhaarBackUrl;
            entity.PanUrl = model.Pan != null ? await _directoryService.UploadFile(model.Pan, entity.Uid, Files.EmployeeDocument, Files.EmployeeDocPrefix) : entity.PanUrl;

            await UpdateAsync(entity);
        }

        /// <summary>
        /// Set image old url if image is not edit or not upload by user
        /// </summary>
        /// <param name="entity"></param>
        ///  <param name="model"></param>
        /// <returns></returns>
        private void SetDocumentUrl(EmployeeIdentity entity, EmployeeIdentity model)
        {
            if (model.AadhaarFront == null)
            {
                model.AadhaarFrontUrl = entity.AadhaarFrontUrl;
            }
            if (model.AadhaarBack == null)
            {
                model.AadhaarBackUrl = entity.AadhaarBackUrl;
            }
            if (model.Pan == null)
            {
                model.PanUrl = entity.PanUrl;
            }
        }
        #endregion
    }
}
