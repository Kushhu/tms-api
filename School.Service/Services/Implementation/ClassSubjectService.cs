// <copyright file="ClassSubjectService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>13-06-2024</date>
// <summary>Implementation of class subject operation</summary>

using Microsoft.EntityFrameworkCore;
using School.Core.Extention;
using School.Core.Extentions;
using School.Data.Constants;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Helpers;
using School.Data.Queries;
using School.Data.Results;
using School.Data.ViewModels;
using School.DB.Context;
using School.JWT;
using School.Repository;
using School.Tenant.Service.Services.Interface;
using System.ComponentModel.DataAnnotations;

namespace School.Tenant.Service.Services.Implementation
{
    /// <summary>
    /// Implementation of the Class Subject Service
    /// </summary>
    public class ClassSubjectService : VmService<ClassSubject, ClassSubjectVm, ClassFilter, Result<ClassSubjectResult>>, IClassSubjectService
    {
        #region 'Declaration'
        private readonly IClassSubjectTeacherLinkService _classSubjectTeacherLinkService;
        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the ClassSubjectService
        /// </summary>
        /// <param name="classSubjectRepository"></param>
        /// <param name="callerService"></param>
        public ClassSubjectService(IRepository<ClassSubject, TenantContext> classSubjectRepository, ICallerService callerService, IClassSubjectTeacherLinkService classSubjectTeacherLinkService)
            : base(classSubjectRepository, callerService)
        {
            _classSubjectTeacherLinkService = classSubjectTeacherLinkService;
        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the class subject
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the class subject matching filter</returns>
        public override async Task<Result<ClassSubjectResult>> GetListAsync(ClassFilter classSubjectFilter)
        {
            Guid classSubjectUid = Guid.Empty;
            IQueryable<ClassSubject> query = (await GetAll())
                                                .Filter<ClassSubject, ClassFilter>(classSubjectFilter, WhereFilter)
                                                .Contains<ClassSubject>(classSubjectFilter, WhereContains)
                                                .Sort<ClassSubject>(classSubjectFilter);

            var firstRecord = query.FirstOrDefault();

            if (firstRecord != null)
            {
                classSubjectUid = firstRecord.Uid;
            }

            int totalCount = query.Count();
            query = query.Paging<ClassSubject>(classSubjectFilter);

            IQueryable<ClassSubjectTeacherLink> queryClassSubjectTeacherLink = (await _classSubjectTeacherLinkService.GetAllAsync()).AsQueryable().Where(cst => cst.ClassSubjectId.Equals(classSubjectUid));

            return new Result<ClassSubjectResult>(
                totalCount: query.Count(),
                pageSize: classSubjectFilter.PageSize,
                pageNum: classSubjectFilter.Page,
                results: from item in query
                         select new ClassSubjectResult(item)
                         {
                             SubjectTeachers = queryClassSubjectTeacherLink.ToClassSubjectTeacherLinkList()
                         });
        }

        /// <summary>
        /// Get Class Subject
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<ClassSubject>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.ClassSubject.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter Class Subject
        /// </summary>
        /// <param name="query">IQueryable<ClassSubject></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<ClassSubject> WhereContains(IQueryable<ClassSubject> query, string k)
        {
            return query.Where(x => (
                x.ClassId.ToString()!.Contains(k)
            ));
        }

        /// <summary>
        /// Filter Class Subject
        /// </summary>
        /// <param name="query">IQueryable<ClassSubject></param>
        /// <param name="filter">Search by id</param>
        /// <returns></returns>
        public override IQueryable<ClassSubject> WhereFilter(IQueryable<ClassSubject> query, ClassFilter filter)
        {
            if (filter.EducationYearId.HasValue)
            {
                query = query.Where(cs => cs.EducationYearId.Equals(filter.EducationYearId));
            }

            if (filter.ClassId.HasValue)
            {
                query = query.Where(cs => cs.ClassId.Equals(filter.ClassId));
            }

            if (filter.ClassShiftLinkId.HasValue)
            {
                query = query.Where(cs => cs.ClassShiftLinkId.Equals(filter.ClassShiftLinkId));
            }

            return query;
        }
        #endregion

        #region 'Post'
        /// <summary>
        /// Validate entity before create
        /// </summary>
        /// <param name="model"></param>
        public override void ValidateAdd(ClassSubjectVm model)
        {
            base.ValidateAdd(model);
            CheckForDuplicateSubjectAsync(model).Wait();
        }

        /// <summary>
        /// Post Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PostAddOperations(ClassSubject entity, ClassSubjectVm model)
        {
            await UpsertClassSubjectServices(entity, model);
        }
        #endregion

        #region 'Put'
        /// <summary>
        /// Pre Update option trigger
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public override void ValidateUpdate(ClassSubjectVm model)
        {
            base.ValidateUpdate(model);
            CheckClassSubjectAvailableAsync(model).Wait();
        }

        /// <summary>
        /// Post Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public override async Task PostUpdateOperations(ClassSubject entity, ClassSubjectVm model)
        {
            await UpsertClassSubjectServices(entity, model);
        }

        /// <summary>
        /// Pre Update option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PreUpdateOperations(ClassSubject entity, ClassSubjectVm model)
        {
            await Task.CompletedTask; ;
        }
        #endregion

        #region 'Private Functions'
        /// <summary>
        /// Add class subject services
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task UpsertClassSubjectServices(ClassSubject entity, ClassSubjectVm model)
        {

            if (model.SubjectTeachers == null || !model.SubjectTeachers.Any())
            {
                await Task.CompletedTask;
                return;
            }

            await ClassSubjectToBeAdded(entity, model);
            await ClassSubjectToBeUpdated(model);
            _repository.DbContext.SaveChanges();
        }

        /// <summary>
        /// Add class subject teacher services that are added during modify class subject
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task ClassSubjectToBeAdded(ClassSubject entity, ClassSubjectVm model)
        {
            var newServicesToBeAdded = model.SubjectTeachers!.Where(x => Guid.Empty.Equals(x.Uid));
            _repository.DbContext.ClassSubjectTeacherLink.AddRange(newServicesToBeAdded!.Select(x => ToClassSubjectTeacherLinkServiceLink(entity, x)));
            await Task.CompletedTask;
        }

        /// <summary>
        /// Update existing class subject service that are modified during class subject update
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task ClassSubjectToBeUpdated(ClassSubjectVm model)
        {
            var existingServicesToBeUpdated = model.SubjectTeachers!.Where(x => !Guid.Empty.Equals(x.Uid));
            ClassSubjectTeacherLink classSubjectTeacherLink;

            foreach (var item in existingServicesToBeUpdated)
            {
                classSubjectTeacherLink = (await _repository.DbContext.ClassSubjectTeacherLink.FindAsync(item.Uid))!;
                if (classSubjectTeacherLink != null)
                {
                    var (updatedEntity, isChanged) = item.CheckChanges(classSubjectTeacherLink);

                    if (item.IsDeleted)
                    {
                        classSubjectTeacherLink.IsDeleted = true;
                        classSubjectTeacherLink.DeletedOn = Utility.GetCurrentDateTime();
                        isChanged = true;
                    }
                    if (isChanged)
                    {
                        classSubjectTeacherLink.UpdatedBy = _callerService.UserUid;
                        _repository.DbContext.ClassSubjectTeacherLink.Update(updatedEntity);
                    }
                }                
            }
        }

        /// <summary>
        /// Get ClassSubjectTeacherLink object
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="x"></param>
        /// <returns></returns>
        private ClassSubjectTeacherLink ToClassSubjectTeacherLinkServiceLink(ClassSubject entity, ClassSubjectTeacherLink x)
        {
            return new ClassSubjectTeacherLink()
            {
                SubjectId = x.SubjectId,
                TeacherId = x.TeacherId,
                ClassSubjectId = entity.Uid,
                CreatedBy = _callerService.UserUid,
                UpdatedBy = _callerService.UserUid,
                TenantId = _callerService.TenantId,
                IsActive = true
            };
        }

        /// <summary>
        /// Return Class subject to class subject result
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public override Result<ClassSubjectResult> ToEntityResult(ClassSubject entity)
        {
            List<ClassSubjectTeacherLink>? classSubjectTeacherLinks = _repository.DbContext.ClassSubjectTeacherLink.Where(cst => cst.ClassSubjectId.Equals(entity.Uid)).ToList();
            ClassSubjectResult classSubjectResult = new(entity)
            {
                SubjectTeachers = classSubjectTeacherLinks
            };

            return new Result<ClassSubjectResult>(classSubjectResult);
        }

        /// <summary>
        /// Validation for duplicate subject
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task CheckForDuplicateSubjectAsync(ClassSubjectVm model)
        {
            ClassSubject? classSubject = await _repository.DbContext.ClassSubject.FirstOrDefaultAsync(x => !x.IsDeleted && x.ClassId.Equals(model.ClassId) && x.ClassShiftLinkId.Equals(model.ClassShiftLinkId) && x.EducationYearId.Equals(model.EducationYearId) && x.TenantId.Equals(_callerService.TenantId));
            if (classSubject != null)
            {
                throw new ValidationException(Message.DuplicateClassSubject);
            }
        }

        /// <summary>
        /// Validation for duplicate subject
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task CheckClassSubjectAvailableAsync(ClassSubjectVm model)
        {
            ClassSubject? classSubject = await _repository.DbContext.ClassSubject.FirstOrDefaultAsync(x => !x.IsDeleted && x.ClassId.Equals(model.ClassId) && x.ClassShiftLinkId.Equals(model.ClassShiftLinkId) && x.EducationYearId.Equals(model.EducationYearId) && x.TenantId.Equals(_callerService.TenantId));
            if (classSubject == null)
            {
                throw new ValidationException(Message.NoClassSubjectAvl);
            }
        }
        #endregion
    }
}
