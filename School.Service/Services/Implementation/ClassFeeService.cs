// <copyright file="ClassFeeService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>13-06-2024</date>
// <summary>Implementation of class fee operation</summary>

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
    /// Implementation of the Class Fee Service
    /// </summary>
    public class ClassFeeService : VmService<ClassFee, ClassFeeVm, ClassFilter, Result<ClassFeeResult>>, IClassFeeService
    {
        #region 'Declaration'
        private readonly IClassFeeStructureService _classFeeStructureService;
        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the ClassFeeService
        /// </summary>
        /// <param name="classFeeRepository"></param>
        /// <param name="callerService"></param>
        public ClassFeeService(IRepository<ClassFee, TenantContext> classFeeRepository, ICallerService callerService, IClassFeeStructureService classFeeStructureService)
            : base(classFeeRepository, callerService)
        {
            _classFeeStructureService = classFeeStructureService;
        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the class fee
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the class fee matching filter</returns>
        public override async Task<Result<ClassFeeResult>> GetListAsync(ClassFilter filter)
        {
            Guid classFeeId = Guid.Empty;
            IQueryable<ClassFee> query = (await GetAll())
                                                .Filter<ClassFee, ClassFilter>(filter, WhereFilter)
                                                .Contains<ClassFee>(filter, WhereContains)
                                                .Sort<ClassFee>(filter);

            var firstRecord = query.FirstOrDefault();
            if (firstRecord != null)
            {
                classFeeId = firstRecord.Uid;
            }

            int totalCount = query.Count();
            query = query.Paging<ClassFee>(filter);

            IQueryable<ClassFeeStructure> queryClassfeeStructure = (await _classFeeStructureService.GetAllAsync()).AsQueryable().Where(cst => cst.ClassFeeId.Equals(classFeeId));

            return new Result<ClassFeeResult>(
                totalCount: totalCount,
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: from item in query
                         select new ClassFeeResult(item)
                         {
                             ClassFeeStructure = queryClassfeeStructure.ToClassFeeStructureList()
                         });
        }

        /// <summary>
        /// Get Class Fee
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<ClassFee>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.ClassFee.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter Class Fee
        /// </summary>
        /// <param name="query">IQueryable<ClassFee></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<ClassFee> WhereContains(IQueryable<ClassFee> query, string k)
        {
            return query.Where(x => (
                x.Name!.Contains(k)
            ));
        }

        /// <summary>
        /// Filter Class Fee
        /// </summary>
        /// <param name="query">IQueryable<ClassFee></param>
        /// <param name="filter">Filter by id</param>
        /// <returns></returns>
        public override IQueryable<ClassFee> WhereFilter(IQueryable<ClassFee> query, ClassFilter filter)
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

        #region 'Add'
        /// <summary>
        /// Validate entity before create
        /// </summary>
        /// <param name="model"></param>
        public override void ValidateAdd(ClassFeeVm model)
        {
            base.ValidateAdd(model);
            CheckForDuplicateFeeAsync(model).Wait();
        }

        /// <summary>
        /// Post Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public override async Task PostAddOperations(ClassFee entity, ClassFeeVm model)
        {
            await UpsertClassFeeServices(entity, model);
        }
        #endregion

        #region 'Update'
        /// <summary>
        /// Post Update option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public override async Task PostUpdateOperations(ClassFee entity, ClassFeeVm model)
        {
            await UpsertClassFeeServices(entity, model);
        }

        /// <summary>
        /// Pre Update option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task PreUpdateOperations(ClassFee entity, ClassFeeVm model)
        {
            entity.UpdatedBy = _callerService.UserUid;
            await Task.CompletedTask;
        }

        /// <summary>
        /// Pre Update option trigger
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public override void ValidateUpdate(ClassFeeVm model)
        {
            base.ValidateUpdate(model);
            CheckFeeAvailableAsync(model).Wait();
        }
        #endregion

        #region 'Private Functions'
        /// <summary>
        /// Add class fee services
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task UpsertClassFeeServices(ClassFee entity, ClassFeeVm model)
        {

            if (model.FeeComponents == null || !model.FeeComponents.Any())
            {
                await Task.CompletedTask;
                return;
            }

            await ClassFeeServiceToBeAdded(entity, model);
            await ClassFeeServiceToBeUpdated(model);
            _repository.DbContext.SaveChanges();
        }

        /// <summary>
        /// Add class fee services that are added during modify class fee
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task ClassFeeServiceToBeAdded(ClassFee entity, ClassFeeVm model)
        {
            var newServicesToBeAdded = model.FeeComponents!.Where(x => Guid.Empty.Equals(x.Uid));
            _repository.DbContext.ClassFeeStructure.AddRange(newServicesToBeAdded!.Select(x => ToClassFeeStructureServiceLink(entity, x)));
            await Task.CompletedTask;
        }

        /// <summary>
        /// Update existing class fee service that are modified during class fee update
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task ClassFeeServiceToBeUpdated(ClassFeeVm model)
        {
            var existingServicesToBeUpdated = model.FeeComponents!.Where(x => !Guid.Empty.Equals(x.Uid));
            ClassFeeStructure classFeeStructure;

            foreach (var item in existingServicesToBeUpdated)
            {
                classFeeStructure = (await _repository.DbContext.ClassFeeStructure.FindAsync(item.Uid))!;
                if (classFeeStructure != null)
                {
                    var classFeeStructureHistry = classFeeStructure.Clone();
                    var (updatedEntity, isChanged) = item.CheckChanges(classFeeStructure);

                    if (item.IsDeleted)
                    {
                        classFeeStructure.IsDeleted = true;
                        classFeeStructure.DeletedOn = Utility.GetCurrentDateTime();
                        isChanged = true;
                    }
                    if (isChanged)
                    {
                        await AddInHistry(classFeeStructureHistry);
                        classFeeStructure.UpdatedBy = _callerService.UserUid;
                        _repository.DbContext.ClassFeeStructure.Update(updatedEntity);
                    }
                }
            }
        }

        /// <summary>
        /// Get ClassFeeStructure object
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="x"></param>
        /// <returns></returns>
        private ClassFeeStructure ToClassFeeStructureServiceLink(ClassFee entity, ClassFeeStructure x)
        {
            return new ClassFeeStructure()
            {
                ClassId = x.ClassId,
                FeeComponentId = x.FeeComponentId,
                Amount = x.Amount,
                ClassFeeId = entity.Uid,
                CreatedBy = _callerService.UserUid,
                UpdatedBy = _callerService.UserUid,
                TenantId = _callerService.TenantId,
                IsActive = true,
            };
        }

        /// <summary>
        /// Save histry of class fee edit
        /// </summary>
        /// <param name="classFeeStructure"></param>
        /// <returns></returns>
        private async Task AddInHistry(ClassFeeStructure classFeeStructure)
        {
            var classFee = await _repository.DbContext.ClassFee.FindAsync(classFeeStructure.ClassFeeId);
            ClassFeeStructureHistory classFeeHistry = new()
            {
                ClassId = classFeeStructure.ClassId,
                Amount = classFeeStructure.Amount,
                ClassFeeStructureId = classFeeStructure.Uid,
                TenantId = classFeeStructure.TenantId,
                Uid = Guid.NewGuid(),
                CreatedBy = classFeeStructure.CreatedBy,
                UpdatedBy = classFeeStructure.UpdatedBy,
                IsActive = classFeeStructure.IsActive,
                IsDeleted = classFeeStructure.IsDeleted,
                UpdatedOn = classFeeStructure.UpdatedOn,
                CreatedOn = classFeeStructure.CreatedOn,
                ClassFeeId = classFeeStructure.ClassFeeId,
                Name = classFee!.Name
            };
            await _repository.DbContext.ClassFeeStructureHistory.AddAsync(classFeeHistry);
        }

        /// <summary>
        /// Return Class fee to class fee result
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public override Result<ClassFeeResult> ToEntityResult(ClassFee entity)
        {
            List<ClassFeeStructure> classFeeStructure = _repository.DbContext.ClassFeeStructure.Where(cfs => cfs.ClassFeeId.Equals(entity.Uid)).ToList();
            ClassFeeResult classFeeResult = new(entity)
            {
                ClassFeeStructure = classFeeStructure
            };

            return new Result<ClassFeeResult>(classFeeResult);
        }

        /// <summary>
        /// Validation for duplicate fee
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task CheckForDuplicateFeeAsync(ClassFeeVm model)
        {
            ClassFee? classFee = await _repository.DbContext.ClassFee.FirstOrDefaultAsync(x => !x.IsDeleted && x.ClassId.Equals(model.ClassId) && x.EducationYearId.Equals(model.EducationYearId) && x.ClassShiftLinkId.Equals(model.ClassShiftLinkId) && x.TenantId.Equals(_callerService.TenantId));
            if (classFee != null)
            {
                throw new ValidationException(Message.DuplicateClassFee);
            }
        }

        /// <summary>
        /// Validation for duplicate fee
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task CheckFeeAvailableAsync(ClassFeeVm model)
        {
            ClassFee? classFee = await _repository.DbContext.ClassFee.FirstOrDefaultAsync(x => !x.IsDeleted && x.ClassId.Equals(model.ClassId) && x.ClassShiftLinkId.Equals(model.ClassShiftLinkId) && x.EducationYearId.Equals(model.EducationYearId) && x.TenantId.Equals(_callerService.TenantId));
            if (classFee == null)
            {
                throw new ValidationException(Message.NoClassFeeAvl);
            }
        }
        #endregion
    }
}
