// <copyright file="EmployeeExperienceService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>13-06-2024</date>
// <summary>Implementation of employee experience interface</summary>

using Microsoft.EntityFrameworkCore;
using School.Core.Helper;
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
    /// Implementation of the Employee Experience Service
    /// </summary>
    public class EmployeeExperienceService : VmService<EmployeeExperience, EmployeeExperience, Filter, Result<EmployeeExperience>>, IEmployeeExperienceService
    {
        #region 'Service Initialization'
        /// <summary>
        /// Directory service Instance
        /// </summary>
        private readonly DirectoryService _directoryService = new DirectoryService();
        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the EmployeeExperienceService
        /// </summary>
        /// <param name="employeeExperienceRepository"></param>
        /// <param name="callerService"></param>
        public EmployeeExperienceService(IRepository<EmployeeExperience, TenantContext> employeeExperienceRepository, ICallerService callerService)
            : base(employeeExperienceRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the employee experience
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the employee experience matching filter</returns>
        public override async Task<Result<EmployeeExperience>> GetListAsync(Filter filter)
        {
            IQueryable<EmployeeExperience> query = (await GetAll())
                                                .Contains<EmployeeExperience>(filter, WhereContains)
                                                .Sort<EmployeeExperience>(filter);

            return new Result<EmployeeExperience>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<EmployeeExperience>(filter));
        }

        /// <summary>
        /// Get employee experience
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<EmployeeExperience>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.EmployeeExperience.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter Employee experience
        /// </summary>
        /// <param name="query">IQueryable<EmployeeExperience></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<EmployeeExperience> WhereContains(IQueryable<EmployeeExperience> query, string k)
        {
            return query.Where(x => (
                x.InstituteName!.Contains(k)
            ));
        }

        /// <summary>
        /// Get Employee Experience Detail
        /// </summary>
        /// <param name="employeeId">EmployeeId<EmployeeExperience></param>
        /// <returns>List of employee experience detail</returns>
        public async Task<Response<List<EmployeeExperience>>> GetExperienceById(Guid employeeId)
        {
            if (employeeId == Guid.Empty)
            {
                return new Response<List<EmployeeExperience>>(Status.Failed, System.Net.HttpStatusCode.BadRequest, Message.SomethingWentWrong);
            }

            List<EmployeeExperience> employeeExperienceInfo = await _repository.DbContext.EmployeeExperience
                                        .Where(e => e.EmployeeId == employeeId && !e.IsDeleted)
                                        .ToListAsync();

            return new Response<List<EmployeeExperience>>(Status.Succeeded, System.Net.HttpStatusCode.OK, employeeExperienceInfo);
        }
        #endregion

        #region 'Add'
        /// <summary>
        /// Validate entity before create
        /// </summary>
        /// <param name="model"></param>
        public override void ValidateAdd(EmployeeExperience model)
        {
            base.ValidateAdd(model);

            if ((model.ExpCertificate != null && !FileHelper.IsPdfOrImage(model.ExpCertificate))
                || (model.RelievingLetter != null && !FileHelper.IsPdfOrImage(model.RelievingLetter)))
            {
                throw new ValidationException(Message.InvalidFileTypeError);
            }

            if (model.ExpCertificate != null && model.RelievingLetter != null)
            {
                Utility.ValidateFileSize(model.ExpCertificate.Length, 200000);
                Utility.ValidateFileSize(model.RelievingLetter.Length, 200000);
            }

        }

        /// <summary>
        /// Post Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PostAddOperations(EmployeeExperience entity, EmployeeExperience model)
        {
            await UploadProfilePicture(entity, model);
        }
        #endregion

        #region 'Update'
        /// <summary>
        /// Validate entity before create
        /// </summary>
        /// <param name="model"></param>
        public override void ValidateUpdate(EmployeeExperience model)
        {
            base.ValidateUpdate(model);
            if ((model.ExpCertificate != null && !FileHelper.IsPdfOrImage(model.ExpCertificate))
                || (model.RelievingLetter != null && !FileHelper.IsPdfOrImage(model.RelievingLetter)))
            {
                throw new ValidationException(Message.InvalidFileTypeError);
            }

            if (model.ExpCertificate != null && model.RelievingLetter != null)
            {
                Utility.ValidateFileSize(model.ExpCertificate.Length, 200000);
                Utility.ValidateFileSize(model.RelievingLetter.Length, 200000);
            }
        }

        /// <summary>
        /// Pre Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PreUpdateOperations(EmployeeExperience entity, EmployeeExperience model)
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
        public override async Task PostUpdateOperations(EmployeeExperience entity, EmployeeExperience model)
        {
            await UploadProfilePicture(entity, model);
        }
        #endregion

        #region Private Functions
        /// <summary>
        /// Upload employee experience certificate picture
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task UploadProfilePicture(EmployeeExperience entity, EmployeeExperience model)
        {
            if (model.ExpCertificate == null && model.RelievingLetter == null)
            {
                await Task.CompletedTask;
                return;
            }

            entity.ExpCertificateUrl = model.ExpCertificate != null ? await _directoryService.UploadFile(model.ExpCertificate, entity.Uid, Files.EmployeeExperiance, Files.EmpExpPrefix) : entity.ExpCertificateUrl;
            entity.RelievingLetterUrl = model.RelievingLetter != null ? await _directoryService.UploadFile(model.RelievingLetter, entity.Uid, Files.EmployeeExperiance, Files.EmpExpPrefix) : entity.RelievingLetterUrl;

            await UpdateAsync(entity);
        }

        /// <summary>
        /// Set document old url if file is not edit or not upload by user
        /// </summary>
        /// <param name="entity"></param>
        ///  <param name="model"></param>
        /// <returns></returns>
        private void SetDocumentUrl(EmployeeExperience entity, EmployeeExperience model)
        {
            if (model.ExpCertificate == null)
            {
                model.ExpCertificateUrl = entity.ExpCertificateUrl;
            }
            if (model.RelievingLetter == null)
            {
                model.RelievingLetterUrl = entity.RelievingLetterUrl;
            }
        }
        #endregion
    }
}
