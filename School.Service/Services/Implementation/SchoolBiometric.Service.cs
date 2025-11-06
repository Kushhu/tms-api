// <copyright file="SchoolBiometricService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Prerak</author>
// <date>24-01-2025</date>
// <summary>Implementation of SchoolBiometric interface</summary>

using KW.FaceAuth.Models;
using KW.FaceAuth.Services.Implementation;
using KW.FaceAuth.Services.Interface;
using Microsoft.EntityFrameworkCore;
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


namespace School.Tenant.Service.Services.Implementation
{
    public class SchoolBiometricService :VmService<SchoolBiometric, SchoolBiometric, Filter,Result<SchoolBiometric>>,ISchoolBiometricService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the SchoolBiometricService
        /// </summary>
        /// <param name="schoolBiometricReposotory"></param>
        /// <param name="callerService"></param>
        public SchoolBiometricService(IRepository<SchoolBiometric, TenantContext> schoolBiometricReposotory, ICallerService callerService)
            : base(schoolBiometricReposotory, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the schoolbiometric
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the SchoolBiometric matching filter</returns>
        public override async Task<Result<SchoolBiometric>> GetListAsync(Filter filter)
        {
            IQueryable<SchoolBiometric> query = (await GetAll())
                                                .Contains<SchoolBiometric>(filter, WhereContains)
                                                .Sort<SchoolBiometric>(filter);

            return new Result<SchoolBiometric>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<SchoolBiometric>(filter));
        }

        /// <summary>
        /// Get schoolbiometric
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<SchoolBiometric>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.SchoolBiometric.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        public override async Task PreAddOperations(SchoolBiometric entity, SchoolBiometric model)
        {
            entity.TenantId = model.SchoolId;
             await Task.CompletedTask;
        }

        public override async Task PreUpdateOperations(SchoolBiometric entity, SchoolBiometric model)
        {
            entity.TenantId = model.SchoolId;
             await Task.CompletedTask;
        }
        /// <summary>
        /// Get Employee Bank Detail
        /// </summary>
        /// <param name="schoolId">StudentId<schoolBiometricDetail></param>
        /// <returns>List of employee bank detail</returns>
        public async Task<Response<SchoolBiometric>> GetBiometricDetailById(Guid schoolId)
        {
            if (schoolId == Guid.Empty)
            {
                return new Response<SchoolBiometric>(Status.Failed, System.Net.HttpStatusCode.BadRequest, Message.SomethingWentWrong);
            }

            SchoolBiometric? schoolBiometricDetail = await _repository.DbContext.SchoolBiometric
                                        .FirstOrDefaultAsync(e => e.TenantId.Equals(schoolId) && !e.IsDeleted);

            if (schoolBiometricDetail == null)
            {
                return new Response<SchoolBiometric>(true,System.Net.HttpStatusCode.NotFound);
            }

            return new Response<SchoolBiometric>(Status.Succeeded, System.Net.HttpStatusCode.OK, schoolBiometricDetail);
        }

        /// <summary>
        /// Filter SchoolBiometric
        /// </summary>
        /// <param name="query">IQueryable<FeeMode></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<SchoolBiometric> WhereContains(IQueryable<SchoolBiometric> query, string k)
        {
            return query.Where(x => (
                x.ApiKey!.Contains(k)
            ));
        }

        /// <summary>
        /// Get biometric config with subject
        /// </summary>
        /// <param name="subject"></param>
        /// <returns></returns>
        public async Task<IFaceSubjectService> GetBiometricConfigWithSubject(string subject)
        {
            SchoolBiometric? schoolBiometric = (await GetBiometricDetailById(_callerService.TenantId))?.Model;
            
            if(schoolBiometric == null)
            {
                return null;
            }
            IFaceSubjectService faceRecognitionService = new FaceSubjectService(new KWFaceAuthConfiguration()
            {
                DetProbThreshold = Convert.ToDecimal(schoolBiometric.DetProbThreshold),
                Limit = Convert.ToInt16(schoolBiometric.Limit),
                ApiKey = schoolBiometric.ApiKey,
                KeyName = schoolBiometric.KeyName,
                FaceRecognitionApiUrl = schoolBiometric.FaceRecognitionApiUrl,
                subject = subject
            });
            return faceRecognitionService;
        }
        #endregion
    }
}

