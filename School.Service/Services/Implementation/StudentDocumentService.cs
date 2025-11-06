// <copyright file="StudentDocumentService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>20-06-2024</date>
// <summary>Implementation of student document operation</summary>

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
    /// Implementation of the Student Document Service
    /// </summary>
    public class StudentDocumentService : VmService<StudentDocument, StudentDocument, Filter, Result<StudentDocument>>, IStudentDocumentService
    {
        private readonly DirectoryService _directoryService = new DirectoryService();
        #region 'Constructor'
        /// <summary>
        /// Constructor of the StudentDocumentService
        /// </summary>
        /// <param name="studentDocumentRepository"></param>
        /// <param name="callerService"></param>
        public StudentDocumentService(IRepository<StudentDocument, TenantContext> studentDocumentRepository, ICallerService callerService)
            : base(studentDocumentRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the student document
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the student document matching filter</returns>
        public override async Task<Result<StudentDocument>> GetListAsync(Filter filter)
        {
            IQueryable<StudentDocument> query = (await GetAll())
                                                .Contains<StudentDocument>(filter, WhereContains)
                                                .Sort<StudentDocument>(filter);

            return new Result<StudentDocument>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<StudentDocument>(filter));
        }

        /// <summary>
        /// Get Student Document
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<StudentDocument>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.StudentDocument.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter Student Document
        /// </summary>
        /// <param name="query">IQueryable<StudentDocument></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<StudentDocument> WhereContains(IQueryable<StudentDocument> query, string k)
        {
            return query.Where(x => (
                x.AadhaarNo!.Contains(k)
            ));
        }

        /// <summary>
        /// Get Student Document Detail
        /// </summary>
        /// <param name="studentId">studentId<Student></param>
        /// <returns>List of student document detail</returns>
        public async Task<Response<StudentDocument>> GetDocumentById(Guid studentId)
        {
            if (studentId == Guid.Empty)
            {
                return new Response<StudentDocument>(Status.Failed, System.Net.HttpStatusCode.BadRequest, Message.SomethingWentWrong);
            }

            StudentDocument? studentDocument = await _repository.DbContext.StudentDocument
                                         .Where(e => e.StudentId == studentId && !e.IsDeleted)
                                         .FirstOrDefaultAsync();

            return new Response<StudentDocument>(Status.Succeeded, System.Net.HttpStatusCode.OK, studentDocument!);
        }
        #endregion

        #region 'Add'
        /// <summary>
        /// Pre Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PreAddOperations(StudentDocument entity, StudentDocument model)
        {
            await base.PreAddOperations(entity, model);
            entity.AadharBackUrl = string.Empty;
            entity.AadharFrontUrl = string.Empty;
            await Task.CompletedTask;
        }

        /// <summary>
        /// Post Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PostAddOperations(StudentDocument entity, StudentDocument model)
        {
            await UploadDocuments(entity, model);
        }
        #endregion

        #region 'Update'
        /// <summary>
        /// Validate entity before create
        /// </summary>
        /// <param name="model"></param>
        public override void ValidateUpdate(StudentDocument model)
        {
            base.ValidateUpdate(model);
        }

        /// <summary>
        /// Pre Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PreUpdateOperations(StudentDocument entity, StudentDocument model)
        {
            await base.PreUpdateOperations(entity, model);
            SetProfileUrl(entity, model);
        }

        /// <summary>
        /// Post Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PostUpdateOperations(StudentDocument entity, StudentDocument model)
        {
            await UploadDocuments(entity, model);
        }
        #endregion

        #region 'Private Functions'
        /// <summary>
        /// Upload identity documents
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        /// <exception cref="ValidationException"></exception>
        private async Task UploadDocuments(StudentDocument entity, StudentDocument model)
        {
            if (entity == null || entity?.Uid == null)
            {
                throw new ValidationException(Message.FailedStudentRecordCreate);
            }

            if (model.AadharFront != null)
            {
                if (!FileHelper.IsImage(model.AadharFront))
                {
                    throw new ValidationException(Message.InvalidFileTypeError);
                }

                entity.AadharFrontUrl = await _directoryService.UploadFile(model.AadharFront, entity.Uid, Files.AadharCard, Files.AadharFront);
            }

            if (model.AadharBack != null)
            {
                if (!FileHelper.IsImage(model.AadharBack))
                {
                    throw new ValidationException(Message.InvalidFileTypeError);
                }

                entity.AadharBackUrl = await _directoryService.UploadFile(model.AadharBack, entity.Uid, Files.AadharCard, Files.AadharBack);
            }
            await UpdateAsync(entity);
        }


        /// <summary>
        /// Set file url when user not upload file at edit time 
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        /// <exception cref="InvalidDataException"></exception>
        private void SetProfileUrl(StudentDocument entity, StudentDocument model)
        {
            if (model.AadharBack == null)
            {
                model.AadharBackUrl = entity.AadharBackUrl;
            }
            if (model.AadharFront == null)
            {
                model.AadharFrontUrl = entity.AadharFrontUrl;
            }
        }
        #endregion
    }
}
