// <copyright file="AssessmentSubjectLinkService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>22-07-2024</date>
// <summary>Implementation of assessment subject operation</summary>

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
using School.Data.Responses;

namespace School.Tenant.Service.Services.Implementation
{
    /// <summary>
    /// Implementation of the Assessment subject Service
    /// </summary>
    public class AssessmentSubjectLinkService : VmService<AssessmentSubjectLink, AssessmentSubjectVm, AssessmentFilter, Result<AssessmentSubjectResult>>, IAssessmentSubjectLinkService
    {
        #region 'Declaration'
        private readonly ISubjectService _subjectService;
        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the AssessmentSubjectLinkService
        /// </summary>
        /// <param name="assessmentSubjectRepository"></param>
        /// <param name="callerService"></param>
        public AssessmentSubjectLinkService(IRepository<AssessmentSubjectLink, TenantContext> assessmentSubjectRepository, ICallerService callerService, ISubjectService subjectService)
            : base(assessmentSubjectRepository, callerService)
        {
            _subjectService = subjectService;
        }
        #endregion

        #region 'Get'
        public override async Task<Result<AssessmentSubjectResult>> GetListAsync(AssessmentFilter filter)
        {
            IQueryable<AssessmentSubjectLink> query = (await GetAll())
                                                .Filter<AssessmentSubjectLink, AssessmentFilter>(filter, WhereFilter)
                                                .Contains<AssessmentSubjectLink>(filter, WhereContains)
                                                .Sort<AssessmentSubjectLink>(filter);

            return new Result<AssessmentSubjectResult>(
                        entity: new AssessmentSubjectResult
                        {
                            Subjects = query.ToAssessmentSubjectLinkList()
                        });
        }

        /// <summary>
        /// Get Assessment Subject
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<AssessmentSubjectLink>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.AssessmentSubjectLink.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter Assessment Subject
        /// </summary>
        /// <param name="query">IQueryable<AssessmentSubjectLink></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<AssessmentSubjectLink> WhereContains(IQueryable<AssessmentSubjectLink> query, string k)
        {
            return query.Where(x => (
                x.AssessmentId!.ToString().Contains(k)
            ));
        }

        /// <summary>
        /// Filter Assessment Subject
        /// </summary>
        /// <param name="query">IQueryable<AssessmentSubject></param>
        /// <param name="filter">Search by id</param>
        /// <returns></returns>
        public override IQueryable<AssessmentSubjectLink> WhereFilter(IQueryable<AssessmentSubjectLink> query, AssessmentFilter filter)
        {
            if (filter.AssessmentId.HasValue)
            {
                query = query.Where(cs => cs.AssessmentId.Equals(filter.AssessmentId));
            }
            return query;
        }
        #endregion

        #region Mobile use

        /// <summary>
        /// returns specified exam's subject details
        /// </summary>
        /// <param name="assesmentId"></param>
        /// <returns></returns>
        public async Task<Response<IQueryable<AssessmentSubjectDetailResult>>> GetSubjectDetails(Guid assesmentId)
        {
            IQueryable<Subject> subjects = (await _subjectService.GetAllAsync()).AsQueryable();

            IQueryable<AssessmentSubjectDetailResult> query = from examSubject in await GetAll()
                                                              where examSubject.AssessmentId == assesmentId
                                                              join subject in subjects on examSubject.SubjectId equals subject.Uid
                                                              select new AssessmentSubjectDetailResult(examSubject, subject);

            return new Response<IQueryable<AssessmentSubjectDetailResult>>(true, System.Net.HttpStatusCode.OK, query);
        }
        #endregion

        #region 'Post'
        /// <summary>
        /// Add bulk data into assessment subject link
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task<Result<AssessmentSubjectResult>> AddAsync(AssessmentSubjectVm model)
        {
            ValidateAdd(model);
            AssessmentSubjectLink entity = ToEntity(model);
            await PreAddOperations(entity, model);
            await AssessmentSubjectServices(model);
            await _repository.SaveAsync();
            entity.AssessmentId = model!.AssessmentId;
            return ToEntityResult(entity);
        }
        #endregion

        #region 'Private Functions'
        /// <summary>
        /// Add assessment subject services
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task AssessmentSubjectServices(AssessmentSubjectVm model)
        {
            if (model.Subjects == null || !model.Subjects.Any())
            {
                await Task.CompletedTask;
                return;
            }

            await AssessmentSubjectToBeAdded(model);
            await AssessmentSubjectToBeUpdated(model);
            _repository.DbContext.SaveChanges();
        }

        /// <summary>
        /// Add assessment subject services that are added during modify assessment subject
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task AssessmentSubjectToBeAdded(AssessmentSubjectVm model)
        {
            var newServicesToBeAdded = model.Subjects!.Where(x => Guid.Empty.Equals(x.Uid));
            foreach (var item in newServicesToBeAdded)
            {
                item.AssessmentId = model.AssessmentId;
            }
            _repository.DbContext.AssessmentSubjectLink.AddRange(newServicesToBeAdded!.Select(x => ToAssessmentSubjectLinkServiceLink(x)));
            await Task.CompletedTask;
        }

        /// <summary>
        /// Update existing assessment subject service that are modified during assessment subject update
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task AssessmentSubjectToBeUpdated(AssessmentSubjectVm model)
        {
            var existingServicesToBeUpdated = model.Subjects!.Where(x => !Guid.Empty.Equals(x.Uid));
            AssessmentSubjectLink assessmentSubjectLink;

            foreach (var item in existingServicesToBeUpdated)
            {
                assessmentSubjectLink = (await _repository.DbContext.AssessmentSubjectLink.FindAsync(item.Uid))!;
                if (assessmentSubjectLink != null)
                {
                    var (updatedEntity, isChanged) = item.CheckChanges(assessmentSubjectLink);

                    if (item.IsDeleted)
                    {
                        assessmentSubjectLink.IsDeleted = true;
                        assessmentSubjectLink.DeletedOn = Utility.GetCurrentDateTime();
                        isChanged = true;
                    }
                    if (isChanged)
                    {
                        assessmentSubjectLink.UpdatedBy = _callerService.UserUid;
                        _repository.DbContext.AssessmentSubjectLink.Update(updatedEntity);
                    }
                }
            }
        }

        /// <summary>
        /// Get AssessmentSubjectLink object
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="x"></param>
        /// <returns></returns>
        private AssessmentSubjectLink ToAssessmentSubjectLinkServiceLink(AssessmentSubjectLink x)
        {
            return new AssessmentSubjectLink()
            {
                SubjectId = x.SubjectId,
                Date = x.Date,
                StartTime = x.StartTime,
                EndTime = x.EndTime,
                TotalMarks = x.TotalMarks,
                CutoffMarks = x.CutoffMarks,
                Status = x.Status,
                AssessmentId = x.AssessmentId,
                CreatedBy = _callerService.UserUid,
                UpdatedBy = _callerService.UserUid,
                TenantId = _callerService.TenantId,
                IsActive = true
            };
        }

        /// <summary>
        /// Return assessment subject to assessment subject result
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public override Result<AssessmentSubjectResult> ToEntityResult(AssessmentSubjectLink entity)
        {
            IQueryable<AssessmentSubjectLink>? assessmentSubjectLink = _repository.DbContext.AssessmentSubjectLink
                   .AsQueryable()
                   .Where(a => a.AssessmentId == entity.AssessmentId && !a.IsDeleted);

            AssessmentSubjectResult assessmentSubjectResult = new()
            {
                Subjects = assessmentSubjectLink.ToAssessmentSubjectLinkList(),
            };

            return new Result<AssessmentSubjectResult>(assessmentSubjectResult);
        }
        #endregion
    }
}
