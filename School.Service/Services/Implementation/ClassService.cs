// <copyright file="ClassService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>13-06-2024</date>
// <summary>Implementation of class operation</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Queries;
using School.Data.Results;
using School.DB.Context;
using School.JWT;
using School.Repository;
using School.Tenant.Service.Services.Interface;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using School.Data.Constants;
using static System.Runtime.InteropServices.JavaScript.JSType;
using School.Data.Responses;

namespace School.Tenant.Service.Services.Implementation
{
    /// <summary>
    /// Implementation of the Class Service
    /// </summary>
    public class ClassService : VmService<Class, Class, ClassListFilter, Result<Class>>, IClassService
    {
        #region 'Declaration'
        private readonly IDivisionService _divisionService;
        private readonly IMediumService _mediumService;
        private readonly ISectionService _sectionService;
        private readonly IStreamService _streamService;
        private readonly IBoardService _boardService;
        private readonly ISubjectService _subjectService;
        private readonly IShiftService _shiftService;
        private readonly IClassShiftService _classShiftService;
        private readonly IClassShiftLinkService _classShiftLinkService;
        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the ClassService
        /// </summary>
        /// <param name="classRepository"></param>
        /// <param name="callerService"></param>
        public ClassService(IRepository<Class, TenantContext> classRepository, ICallerService callerService, 
                                IDivisionService divisionService, IMediumService mediumService, ISectionService sectionService, 
                                IStreamService streamService, IBoardService boardService, ISubjectService subjectService, 
                                IShiftService shiftService, IClassShiftLinkService classShiftLinkService, IClassShiftService classShiftService)
            : base(classRepository, callerService)
        {
            _divisionService = divisionService;
            _mediumService = mediumService;
            _sectionService = sectionService;
            _streamService = streamService;
            _boardService = boardService;
            _subjectService = subjectService;
            _shiftService = shiftService;
            _classShiftLinkService = classShiftLinkService;
            _classShiftService = classShiftService;
        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the class
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the class matching filter</returns>
        public override async Task<Result<Class>> GetListAsync(ClassListFilter filter)
        {
            IQueryable<Class> query = (await GetAll())
                                                .Filter<Class, ClassListFilter>(filter, WhereFilter)
                                                .Contains<Class>(filter, WhereContains)
                                                .Sort<Class>(filter);

            return new Result<Class>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<Class>(filter));
        }

        /// <summary>
        /// Get Class
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<Class>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.Class.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter Class
        /// </summary>
        /// <param name="query">IQueryable<Class></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<Class> WhereContains(IQueryable<Class> query, string k)
        {
            var matchingDivisionIds = (_divisionService.GetAllAsync()).Result.Where(d => d.Name!.Contains(k, StringComparison.OrdinalIgnoreCase)).Select(d => d.Uid);
            var matchingMediumIds = (_mediumService.GetAllAsync()).Result.Where(m => m.Name!.Contains(k, StringComparison.OrdinalIgnoreCase)).Select(m => m.Uid);
            var matchingSectionIds = (_sectionService.GetAllAsync()).Result.Where(s => s.Name!.Contains(k, StringComparison.OrdinalIgnoreCase)).Select(s => s.Uid);
            var matchingStreamIds = (_streamService.GetAllAsync()).Result.Where(s => s.Name!.Contains(k, StringComparison.OrdinalIgnoreCase)).Select(s => s.Uid);
            var matchingBoardIds = (_boardService.GetAllAsync()).Result.Where(s => s.Name!.Contains(k, StringComparison.OrdinalIgnoreCase)).Select(s => s.Uid);
            var matchingSubjectIds = (_subjectService.GetAllAsync()).Result.Where(s => s.Name!.Contains(k, StringComparison.OrdinalIgnoreCase)).Select(s => s.Uid);

            return query.Where(x => (
                x.Name!.Contains(k) ||
                matchingDivisionIds.Contains(x.DivisionId) ||
                matchingMediumIds.Contains(x.MediumId) ||
                matchingSectionIds.Contains(x.SectionId) ||
                matchingBoardIds.Contains(x.BoardId) ||
                (x.MainSubject.HasValue && matchingSubjectIds.Contains(x.MainSubject.Value))
            ));
        }
        /// <summary>
        /// Filter Student
        /// </summary>
        /// <param name="query">IQueryable<ClassStudent></param>
        /// <param name="filter">Search by id</param>
        /// <returns></returns>
        public override IQueryable<Class> WhereFilter(IQueryable<Class> query, ClassListFilter filter)
        {
            if (filter.DivisionId.HasValue)
            {
                query = query.Where(cs => cs.DivisionId.Equals(filter.DivisionId));
            }
            if (filter.MediumId.HasValue)
            {
                query = query.Where(cs => cs.MediumId.Equals(filter.MediumId));
            }
            if (filter.BoardId.HasValue)
            {
                query = query.Where(cs => cs.BoardId.Equals(filter.BoardId));
            }
            if (filter.MainSubjectId.HasValue)
            {
                query = query.Where(cs => cs.MainSubject.Equals(filter.MainSubjectId));
            }
            if (filter.StreamId.HasValue)
            {
                query = query.Where(cs => cs.StreamId.Equals(filter.StreamId));
            }
            return query;
        }
        #endregion

        #region 'Post'
        public override void ValidateAdd(Class model)
        {
            base.ValidateAdd(model);
            CheckForDuplicateAsync(model).Wait();
        }
        #endregion

        #region 'Update'
        public override void ValidateUpdate(Class model)
        {
            base.ValidateUpdate(model);
            CheckForDuplicateAsync(model, model.Uid).Wait();
        }
        #endregion

        #region 'Private Functions'
        /// <summary>
        /// Validation for duplicate class
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        private async Task CheckForDuplicateAsync(Class item, Guid? uId = null)
        {
            Class? record = await _repository.DbContext.Class.FirstOrDefaultAsync(c => !c.IsDeleted
                                                                && c.TenantId.Equals(_callerService.TenantId)
                                                                && c.Name!.Equals(item.Name)
                                                                && c.BoardId.Equals(item.BoardId)
                                                                && c.DivisionId.Equals(item.DivisionId)
                                                                && c.MediumId.Equals(item.MediumId)
                                                                && c.MainSubject.Equals(item.MainSubject)
                                                                && c.StreamId.Equals(item.StreamId)
                                                                && (uId == null || c.Uid != uId));

            if(record != null)
            {
                throw new ValidationException(Message.DuplicateDataCode);
            }
        }

        /// <summary>
        /// Get list of class section shift combination list of education year
        /// </summary>
        /// <param name="educationYearId"></param>
        /// <returns></returns>
        public async Task<Response<ClassSelectResult>> GetClassShiftSectionCombinations(Guid educationYearId)
        {
            List<ClassSelection> selectionData = [];
            List<Class> classes = (await GetAllAsync()).Where(c => c.TenantId.Equals(_callerService.TenantId)).ToList();
            List<ClassShift> classShifts = (await _classShiftService.GetAllAsync()).Where(c => c.TenantId.Equals(_callerService.TenantId) && c.EducationYearId.Equals(educationYearId)).ToList();
            List<ClassShiftLink> classShiftLink = (await _classShiftLinkService.GetAllAsync()).Where(c => c.TenantId.Equals(_callerService.TenantId)).ToList();
            
            List<Shift> shift = (await _shiftService.GetAllAsync()).Where(c => c.TenantId.Equals(_callerService.TenantId)).ToList();
            List<Section> section = (await _sectionService.GetAllAsync()).Where(c => c.TenantId.Equals(_callerService.TenantId)).ToList();

            var result = from s in classShifts
                         join classShiftLinkData in classShiftLink on s.Uid equals classShiftLinkData.ClassShiftId
                         join c in classes on s.ClassId equals c.Uid
                         join sc in section on classShiftLinkData.SectionId equals sc.Uid
                         select new ClassSelection(classShiftLinkData, c, sc);
            
            ClassSelectResult data = new ClassSelectResult
            {
                ClassSelection = result.ToList()
            };

            return new Response<ClassSelectResult>(Status.Succeeded, System.Net.HttpStatusCode.OK, data);
        }
        #endregion
    }
}
