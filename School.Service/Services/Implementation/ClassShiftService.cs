// <copyright file="ClassSubjectService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>13-06-2024</date>
// <summary>Implementation of class subject operation</summary>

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
using School.Core.Extentions;
using School.Core.Extention;
using Microsoft.EntityFrameworkCore;
using School.Data.Constants;
using System.ComponentModel.DataAnnotations;

namespace School.Tenant.Service.Services.Implementation
{
    /// <summary>
    /// Implementation of the Class Shift Service
    /// </summary>
    public class ClassShiftService : VmService<ClassShift, ClassShiftVm, ClassFilter, Result<ClassShiftResult>>, IClassShiftService
    {
        #region 'Declaration'
        private readonly IClassShiftLinkService _classShiftService;
        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the ClassShiftService
        /// </summary>
        /// <param name="classShiftRepository"></param>
        /// <param name="callerService"></param>
        public ClassShiftService(IRepository<ClassShift, TenantContext> classShiftRepository, ICallerService callerService, IClassShiftLinkService classShiftLinkService)
            : base(classShiftRepository, callerService)
        {
            _classShiftService = classShiftLinkService;
        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the class shift
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the class shift matching filter</returns>
        public override async Task<Result<ClassShiftResult>> GetListAsync(ClassFilter filter)
        {
            Guid classShiftId = Guid.Empty;
            IQueryable<ClassShift> query = (await GetAll())
                                                .Filter<ClassShift, ClassFilter>(filter, WhereFilter)
                                                .Contains<ClassShift>(filter, WhereContains)
                                                .Sort<ClassShift>(filter);

            var firstRecord = query.FirstOrDefault();
            if (firstRecord != null)
            {
                classShiftId = firstRecord.Uid;
            }

            int totalCount = query.Count();
            query = query.Paging<ClassShift>(filter);

            IQueryable<ClassShiftLink> queryClassfeeStructure = (await _classShiftService.GetAllAsync()).AsQueryable().Where(cst => cst.ClassShiftId.Equals(classShiftId));

            return new Result<ClassShiftResult>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: from item in query

                         select new ClassShiftResult(item)
                         {
                             ShiftLink = queryClassfeeStructure.ToClassShiftLinkList()
                         });
        }

        /// <summary>
        /// Get Class Subject
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<ClassShift>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.ClassShift.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter Class Shift
        /// </summary>
        /// <param name="query">IQueryable<ClassShift></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<ClassShift> WhereContains(IQueryable<ClassShift> query, string k)
        {
            return query.Where(x => (
                x.ClassId.ToString()!.Contains(k)
            ));
        }

        /// <summary>
        /// Filter Class Shift
        /// </summary>
        /// <param name="query">IQueryable<ClassShift></param>
        /// <param name="filter">Filter by id</param>
        /// <returns></returns>
        public override IQueryable<ClassShift> WhereFilter(IQueryable<ClassShift> query, ClassFilter filter)
        {
            if (filter.EducationYearId.HasValue)
            {
                query = query.Where(cs => cs.EducationYearId.Equals(filter.EducationYearId));
            }

            if (filter.ClassId.HasValue)
            {
                query = query.Where(cs => cs.ClassId.Equals(filter.ClassId));
            }

            return query;
        }
        #endregion

        #region 'Add'
        /// <summary>
        /// Validate entity before create
        /// </summary>
        /// <param name="model"></param>
        public override void ValidateAdd(ClassShiftVm model)
        {
            base.ValidateAdd(model);
            CheckForDuplicateShiftAsync(model).Wait();
        }

        /// <summary>
        /// Pre Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PostAddOperations(ClassShift entity, ClassShiftVm model)
        {
            await UpsertClassShiftServices(entity, model);
        }
        #endregion

        #region 'Edit'
        /// <summary>
        /// Post Update option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public override async Task PostUpdateOperations(ClassShift entity, ClassShiftVm model)
        {
            await UpsertClassShiftServices(entity, model);
        }

        /// <summary>
        /// Pre Update option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PreUpdateOperations(ClassShift entity, ClassShiftVm model)
        {
            await Task.CompletedTask; ;
        }

        /// <summary>
        /// Pre Update option trigger
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public override void ValidateUpdate(ClassShiftVm model)
        {
            base.ValidateUpdate(model);
            CheckClassShiftAvailableAsync(model).Wait();
        }
        #endregion

        #region 'Function'
        /// <summary>
        /// Add class shift services
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task UpsertClassShiftServices(ClassShift entity, ClassShiftVm model)
        {

            if (model.ShiftLink == null || !model.ShiftLink.Any())
            {
                await Task.CompletedTask;
                return;
            }

            await ClassShiftServiceToBeAdded(entity, model);
            await ClassShiftServiceToBeUpdated(model);
            _repository.DbContext.SaveChanges();
        }

        /// <summary>
        /// Add class shift services that are added during modify class shift
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task ClassShiftServiceToBeAdded(ClassShift entity, ClassShiftVm model)
        {
            var newServicesToBeAdded = model.ShiftLink!.Where(x => Guid.Empty.Equals(x.Uid));
            _repository.DbContext.ClassShiftLink.AddRange(newServicesToBeAdded!.Select(x => ToClassShiftLinkServiceLink(entity, x)));
            await Task.CompletedTask;
        }

        /// <summary>
        /// Update existing class shift service that are modified during class shift update
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task ClassShiftServiceToBeUpdated(ClassShiftVm model)
        {
            var existingServicesToBeUpdated = model.ShiftLink!.Where(x => !Guid.Empty.Equals(x.Uid));
            ClassShiftLink classShiftLink;

            foreach (var item in existingServicesToBeUpdated)
            {
                classShiftLink = (await _repository.DbContext.ClassShiftLink.FindAsync(item.Uid))!;
                if (classShiftLink != null)
                {
                    var (updatedEntity, isChanged) = item.CheckChanges(classShiftLink);

                    if (item.IsDeleted)
                    {
                        classShiftLink.IsDeleted = true;
                        classShiftLink.DeletedOn = Utility.GetCurrentDateTime();
                        isChanged = true;
                    }
                    if (isChanged)
                    {
                        classShiftLink.UpdatedBy = _callerService.UserUid;
                        _repository.DbContext.ClassShiftLink.Update(updatedEntity);
                    }
                }
            }
        }

        /// <summary>
        /// Get ClassShiftLink object
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="x"></param>
        /// <returns></returns>
        private ClassShiftLink ToClassShiftLinkServiceLink(ClassShift entity, ClassShiftLink x)
        {
            return new ClassShiftLink()
            {
                ShiftId = x.ShiftId,
                SectionId = x.SectionId,
                TeacherId = x.TeacherId,
                ClassShiftId = entity.Uid,
                CreatedBy = _callerService.UserUid,
                UpdatedBy = _callerService.UserUid,
                TenantId = _callerService.TenantId,
                IsActive = true
            };
        }

        /// <summary>
        /// Return Class shift to class shift result
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public override Result<ClassShiftResult> ToEntityResult(ClassShift entity)
        {
            List<ClassShiftLink>? queryClassShiftLink = _repository.DbContext.ClassShiftLink
        .Where(cs => cs.ClassShiftId.Equals(entity.Uid))
        .ToClassShiftLinkList();

            ClassShiftResult classShiftResult = new ClassShiftResult(entity)
            {
                ShiftLink = queryClassShiftLink 
            };
            return new Result<ClassShiftResult>(classShiftResult);
        }

        /// <summary>
        /// Validation for duplicate shift
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task CheckForDuplicateShiftAsync(ClassShiftVm model)
        {
            ClassShift? classShift = await _repository.DbContext.ClassShift.FirstOrDefaultAsync(x => !x.IsDeleted && x.ClassId.Equals(model.ClassId) && x.EducationYearId.Equals(model.EducationYearId) && x.TenantId.Equals(_callerService.TenantId));
            if (classShift != null)
            {
                throw new ValidationException(Message.DuplicateClassShift);
            }
        }

        /// <summary>
        /// Validation for duplicate shift
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task CheckClassShiftAvailableAsync(ClassShiftVm model)
        {
            ClassShift? classShift = await _repository.DbContext.ClassShift.FirstOrDefaultAsync(x => !x.IsDeleted && x.ClassId.Equals(model.ClassId) && x.EducationYearId.Equals(model.EducationYearId) && x.TenantId.Equals(_callerService.TenantId));
            if (classShift == null)
            {
                throw new ValidationException(Message.NoClassShiftAvl);
            }
        }
        #endregion
    }
}
