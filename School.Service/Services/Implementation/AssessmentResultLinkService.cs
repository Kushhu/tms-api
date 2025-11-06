// <copyright file="AssessmentResultLinkService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>08-08-2024</date>
// <summary>Implementation of assessment result link</summary>

using School.Core.Extention;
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

namespace School.Tenant.Service.Services.Implementation
{
    /// <summary>
    /// Implementation of the assessment result interface
    /// </summary>
    public class AssessmentResultLinkService : VmService<AssessmentResultLink, AssessmentResultLinkVm, AssessmentFilter, Result<AssessmentResultLinkResult>>, IAssessmentResultLinkService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the AssessmentResultLinkService
        /// </summary>
        /// <param name="assessmentResultLinkRepository"></param>
        /// <param name="callerService"></param>
        public AssessmentResultLinkService(IRepository<AssessmentResultLink, TenantContext> assessmentResultLinkRepository, ICallerService callerService)
            : base(assessmentResultLinkRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the assessment result
        /// </summary>
        /// <param name="filter">Object of the filter assessment result</param>
        /// <returns>List of the assessment result matching filter</returns>
        public override async Task<Result<AssessmentResultLinkResult>> GetListAsync(AssessmentFilter filter)
        {
            IQueryable<AssessmentResultLink> query = (await GetAll())
                                                .Filter<AssessmentResultLink, AssessmentFilter>(filter, WhereFilter)
                                                .Contains<AssessmentResultLink>(filter, WhereContains)
                                                .Sort<AssessmentResultLink>(filter);

            Assessment? assessment = _repository.DbContext.Assessment.Where(t => t.Uid.Equals(filter.AssessmentId)).FirstOrDefault();

            return new Result<AssessmentResultLinkResult>(
                        entity: new AssessmentResultLinkResult(assessment!)
                        {
                            Result = query.ToAssessmentResultLinkList()
                        });
        }

        /// <summary>
        /// Get AssessmentResultLink
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<AssessmentResultLink>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.AssessmentResultLink.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter AssessmentResultLink
        /// </summary>
        /// <param name="query">IQueryable<AssessmentResultLink></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<AssessmentResultLink> WhereContains(IQueryable<AssessmentResultLink> query, string k)
        {
            return query.Where(x => (
                x.ObtainMarks!.ToString().Contains(k)
            ));
        }

        /// <summary>
        /// Filter Assessment result
        /// </summary>
        /// <param name="query">IQueryable<AssessmentResultLink></param>
        /// <param name="filter">Search by id</param>
        /// <returns></returns>
        public override IQueryable<AssessmentResultLink> WhereFilter(IQueryable<AssessmentResultLink> query, AssessmentFilter filter)
        {
            if (filter.AssessmentId.HasValue && filter.SubjectId.HasValue)
            {
                query = query.Where(cs => cs.AssessmentId.Equals(filter.AssessmentId) && cs.SubjectId.Equals(filter.SubjectId));
            }
            return query;
        }
        #endregion

        #region 'Post'
        /// <summary>
        /// Add bulk data into assessment result link
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task<Result<AssessmentResultLinkResult>> AddAsync(AssessmentResultLinkVm model)
        {
            ValidateAdd(model);
            AssessmentResultLink entity = ToEntity(model);
            await PreAddOperations(entity, model);
            await AssessmentResultServices(model);
            await _repository.SaveAsync();
            entity.AssessmentId = model!.AssessmentId;
            return ToEntityResult(entity);
        }
        #endregion

        #region 'Private Functions'
        /// <summary>
        /// Add assessment result services
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task AssessmentResultServices(AssessmentResultLinkVm model)
        {
            if (model.Result == null || !model.Result.Any())
            {
                await Task.CompletedTask;
                return;
            }

            await AssessmentResultLinkToBeAdded(model);
            await AssessmentResultLinkToBeUpdated(model);
            _repository.DbContext.SaveChanges();
        }

        /// <summary>
        /// Add assessment result services that are added during modify assessment result
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task AssessmentResultLinkToBeAdded(AssessmentResultLinkVm model)
        {
            var newServicesToBeAdded = model.Result!.Where(x => Guid.Empty.Equals(x.Uid));
            _repository.DbContext.AssessmentResultLink.AddRange(newServicesToBeAdded!.Select(x => ToAssessmentResultLinkServiceLink(x)));
            await Task.CompletedTask;
        }

        /// <summary>
        /// Update existing assessment result service that are modified during assessment result update
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task AssessmentResultLinkToBeUpdated(AssessmentResultLinkVm model)
        {
            var existingServicesToBeUpdated = model.Result!.Where(x => !Guid.Empty.Equals(x.Uid));
            AssessmentResultLink assessmentResultLink;

            foreach (var item in existingServicesToBeUpdated)
            {
                assessmentResultLink = (await _repository.DbContext.AssessmentResultLink.FindAsync(item.Uid))!;
                if (assessmentResultLink != null)
                {
                    var (updatedEntity, isChanged) = item.CheckChanges(assessmentResultLink);

                    if (item.IsDeleted)
                    {
                        assessmentResultLink.IsDeleted = true;
                        assessmentResultLink.DeletedOn = Utility.GetCurrentDateTime();
                        isChanged = true;
                    }
                    if (isChanged)
                    {
                        assessmentResultLink.UpdatedBy = _callerService.UserUid;
                        _repository.DbContext.AssessmentResultLink.Update(updatedEntity);
                    }
                }
            }
        }

        /// <summary>
        /// Get AssessmentResultLink object
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="x"></param>
        /// <returns></returns>
        private AssessmentResultLink ToAssessmentResultLinkServiceLink(AssessmentResultLink x)
        {
            return new AssessmentResultLink()
            {
                SubjectId = x.SubjectId,
                ObtainMarks = x.ObtainMarks,
                Attendance = x.Attendance,
                StudentId = x.StudentId,
                ClassId = x.ClassId,
                AssessmentSubjectLinkId = x.AssessmentSubjectLinkId,
                AssessmentId = x.AssessmentId,
                CreatedBy = _callerService.UserUid,
                UpdatedBy = _callerService.UserUid,
                TenantId = _callerService.TenantId,
                IsActive = true
            };
        }

        /// <summary>
        /// Return assessment result to assessment result link result
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public override Result<AssessmentResultLinkResult> ToEntityResult(AssessmentResultLink entity)
        {
            IQueryable<AssessmentResultLink>? AssessmentResultLink = _repository.DbContext.AssessmentResultLink
                   .AsQueryable()
                   .Where(a => a.AssessmentId == entity.AssessmentId);

            Assessment? assessment = _repository.DbContext.Assessment.Where(a => a.Uid.Equals(entity.AssessmentId)).FirstOrDefault();

            AssessmentResultLinkResult assessmentResultLinkResult = new(assessment!)
            {
                Result = AssessmentResultLink.ToList(),
            };

            return new Result<AssessmentResultLinkResult>(assessmentResultLinkResult);
        }
        #endregion
    }
}
