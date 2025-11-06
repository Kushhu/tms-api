// <copyright file="EmployeeEducationService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>13-06-2024</date>
// <summary>Implementation of employee education interface</summary>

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
    /// Implementation of the employee education
    /// </summary>
    public class EmployeeEducationService : VmService<EmployeeEducation, EmployeeEducation, Filter, Result<EmployeeEducation>>, IEmployeeEducationService
    {
        #region 'Service Initialization'
        /// <summary>
        /// Directory service Instance
        /// </summary>
        private readonly DirectoryService _directoryService = new DirectoryService();
        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the EmployeeEducationServise
        /// </summary>
        /// <param name="employeeEducationRepository"></param>
        /// <param name="callerService"></param>
        public EmployeeEducationService(IRepository<EmployeeEducation, TenantContext> employeeEducationRepository, ICallerService callerService)
            : base(employeeEducationRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the employee education
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the employee education matching filter</returns>
        public override async Task<Result<EmployeeEducation>> GetListAsync(Filter filter)
        {
            IQueryable<EmployeeEducation> query = (await GetAll())
                                                .Contains<EmployeeEducation>(filter, WhereContains)
                                                .Sort<EmployeeEducation>(filter);

            return new Result<EmployeeEducation>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<EmployeeEducation>(filter));
        }

        /// <summary>
        /// Get Employee Education
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<EmployeeEducation>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.EmployeeEducation.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter Employee Education
        /// </summary>
        /// <param name="query">IQueryable<EmployeeEducation></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<EmployeeEducation> WhereContains(IQueryable<EmployeeEducation> query, string k)
        {
            return query.Where(x => (
               x.InstituteName!.Contains(k) ||
               x.Result!.Contains(k)
           ));
        }

        /// <summary>
        /// Get Employee Education Detail
        /// </summary>
        /// <param name="employeeId">EmployeeId<EmployeeEducation></param>
        /// <returns>List of employee education detail</returns>
        public async Task<Response<List<EmployeeEducation>>> GetEducationById(Guid employeeId)
        {
            if (employeeId == Guid.Empty)
            {
                return new Response<List<EmployeeEducation>>(Status.Failed, System.Net.HttpStatusCode.BadRequest, Message.SomethingWentWrong);
            }

            List<EmployeeEducation> educationYears = await _repository.DbContext.EmployeeEducation
                                        .Where(e => e.EmployeeId == employeeId && !e.IsDeleted)
                                        .ToListAsync();

            return new Response<List<EmployeeEducation>>(Status.Succeeded, System.Net.HttpStatusCode.OK, educationYears);
        }
        #endregion

        #region 'Add'
        /// <summary>
        /// Validate entity before create
        /// </summary>
        /// <param name="model"></param>
        public override void ValidateAdd(EmployeeEducation model)
        {
            base.ValidateAdd(model);
            if (model.Certificate != null)
            {
                if (!FileHelper.IsPdfOrImage(model.Certificate))
                {
                    throw new ValidationException(Message.InvalidFileTypeError);
                }
                if (model.Certificate != null)
                {
                    Utility.ValidateFileSize(model.Certificate.Length, 200000);
                }
            }
        }


        /// <summary>
        /// Post Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PostAddOperations(EmployeeEducation entity, EmployeeEducation model)
        {
            await UploadProfilePicture(entity, model);
        }
        #endregion

        #region 'Update'
        /// <summary>
        /// Validate entity before create
        /// </summary>
        /// <param name="model"></param>
        public override void ValidateUpdate(EmployeeEducation model)
        {
            base.ValidateUpdate(model);
            if (model.Certificate != null && !FileHelper.IsPdfOrImage(model.Certificate))
            {
                throw new ValidationException(Message.InvalidFileTypeError);
            }
            if (model.Certificate != null)
            {
                Utility.ValidateFileSize(model.Certificate.Length, 200000);
            }

        }

        /// <summary>
        /// Pre Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PreUpdateOperations(EmployeeEducation entity, EmployeeEducation model)
        {
            await base.PreUpdateOperations(entity, model);
            SetEducationUrl(entity, model);
        }

        /// <summary>
        /// Post Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PostUpdateOperations(EmployeeEducation entity, EmployeeEducation model)
        {
            await UploadProfilePicture(entity, model);
        }
        #endregion

        #region Private Functions
        /// <summary>
        /// Upload employee education certificate picture
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        /// <exception cref="InvalidDataException"></exception>
        private async Task UploadProfilePicture(EmployeeEducation entity, EmployeeEducation model)
        {
            if (model.Certificate == null)
            {
                await Task.CompletedTask;
                return;
            }

            entity.CertificatePath = await _directoryService.UploadFile(model.Certificate, entity.Uid, Files.EmployeeEducation, Files.EmployeeEducationPrefix);

            if (string.IsNullOrEmpty(entity.CertificatePath))
            {
                throw new InvalidDataException(Message.LogoUploadFailed);
            }

            await UpdateAsync(entity);
        }

        /// <summary>
        /// Set image old url if image is not edit or not upload by user
        /// </summary>
        /// <param name="entity"></param>
        ///  <param name="model"></param>
        /// <returns></returns>
        private void SetEducationUrl(EmployeeEducation entity, EmployeeEducation model)
        {
            if (model.Certificate == null)
            {
                model.CertificatePath = model.CertificatePath == null ? entity.CertificatePath : model.CertificatePath;
            }
        }
        #endregion
    }
}
