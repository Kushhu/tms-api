// <copyright file="StudentFamilyInfoService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Prerak</author>
// <date>20-09-2024</date>
// <summary>Implementation of student family info operation</summary>

using Microsoft.EntityFrameworkCore;
using School.Data.Constants;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Queries;
using School.Data.Results;
using School.DB.Context;
using School.JWT;
using School.Repository;
using School.Data.Responses;
using School.Tenant.Service.Services.Interface;
using System.ComponentModel.DataAnnotations;


namespace School.Tenant.Service.Services.Implementation
{
    /// <summary>
    /// Implementation of the Student Family Service
    /// </summary>
    public class StudentFamilyInfoService : VmService<StudentFamilyInfo,StudentFamilyInfo,Filter,Result<StudentFamilyInfo>> , IStudentFamilyInfoService
    {

        #region 'Constructor'
        /// <summary>
        /// Constructor of the StudentFamilyInfoService
        /// </summary>
        /// <param name="studentFamilyInfoRepository"></param>
        /// <param name="callerService"></param>
        
        public StudentFamilyInfoService(IRepository<StudentFamilyInfo,TenantContext> studentFamilyInfoRepository,ICallerService callerService):
            base(studentFamilyInfoRepository,callerService)
        { }
        #endregion


        #region 'Get'
        /// <summary>
        /// Get list of the student family info
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the student family info matching filter</returns>
        public override async Task<Result<StudentFamilyInfo>> GetListAsync(Filter filter)
        {
            IQueryable<StudentFamilyInfo> query = (await GetAll())
                                                .Contains<StudentFamilyInfo>(filter, WhereContains)
                                                .Sort<StudentFamilyInfo>(filter);

            return new Result<StudentFamilyInfo>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<StudentFamilyInfo>(filter));
        }

        /// <summary>
        /// Get Student Family Info
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<StudentFamilyInfo>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.StudentFamilyInfo.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter Student Family Info
        /// </summary>
        /// <param name="query">IQueryable<StudentFamilyInfo></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<StudentFamilyInfo> WhereContains(IQueryable<StudentFamilyInfo> query, string k)
        {
            return query.Where(x => (
                x.Name!.Contains(k) ||
                x.Education!.Contains(k) ||
                x.ContactNumber!.Contains(k)
            ));
        }


        /// <summary>
        /// Get Student Family Detail
        /// </summary>
        /// <param name="studentId">StudentId<StudentFamilyInfo></param>
        /// <returns>List of Student Family info detail</returns>
        public async Task<Response<List<StudentFamilyInfo>>> GetFamilyById(Guid studentId)
        {
            if (studentId == Guid.Empty)
            {
                return new Response<List<StudentFamilyInfo>>(Status.Failed, System.Net.HttpStatusCode.BadRequest, Message.SomethingWentWrong);
            }

            List<StudentFamilyInfo> studentFamilyInfo = await _repository.DbContext.StudentFamilyInfo
                                        .Where(e => e.StudentId == studentId && !e.IsDeleted)
                                        .ToListAsync();

            return new Response<List<StudentFamilyInfo>>(Status.Succeeded, System.Net.HttpStatusCode.OK, studentFamilyInfo);
        }



        #endregion

        #region 'Add'
        /// <summary>
        /// Validate entity before create
        /// </summary>
        /// <param name="model"></param>
        public override void ValidateAdd(StudentFamilyInfo model)
        {
            base.ValidateAdd(model);
            CheckStudentFamailyInfoName(model.Name);
        }
        #endregion

        #region 'Update'
        /// <summary>
        /// Pre Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PreUpdateOperations(StudentFamilyInfo entity, StudentFamilyInfo model)
        {
            await base.PreUpdateOperations(entity, model);
            CheckStudentFamailyInfoName(model.Name);
        }
        #endregion

        #region 'Private Function'
        /// <summary>
        /// Validation for duplicate name
        /// </summary>
        /// <param name="name"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        private void CheckForDuplicateName(string name, Guid? uid)
        {
            StudentFamilyInfo? studentFamilyInfo = _repository.DbContext.StudentFamilyInfo.Where(f => !f.IsDeleted && f.Name!.Equals(name) && f.TenantId.Equals(_callerService.TenantId) && (!uid.HasValue || f.Uid != uid.Value)).FirstOrDefault();
            if (studentFamilyInfo != null)
            {
                throw new ValidationException(Message.DuplicateStudentFamilyInfo);
            }
        }

        /// <summary>
        /// Validation for null value
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        private void CheckStudentFamailyInfoName(string? name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ValidationException(Message.StudentFamilyInfoNameNotNull);
            }
        }
        #endregion
    }
}
