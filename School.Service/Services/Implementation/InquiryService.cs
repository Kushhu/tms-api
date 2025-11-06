// <copyright file=InquiryService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2025 All Rights Reserved
// </copyright>
// <author>Hiren</author>
// <date>18-03-2025</date>
// <summary>Implementation of Inquiry interface</summary>

using School.Data.Constants;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Queries;
using School.Data.Results;
using School.DB.Context;
using School.JWT;
using School.Repository;
using School.Tenant.Service.Services.Interface;
using System.ComponentModel.DataAnnotations;

namespace School.Tenant.Service.Services.Implementation
{
    /// <summary>
    /// Implementation of the Inquiry interface
    /// </summary>
    public class InquiryService : VmService<Inquiry, Inquiry, InquiryFilter, Result<Inquiry>>, IInquiryService
    {
        public readonly IStudentService _studentService;
        #region Constructor
        /// <summary>
        /// Constructor of the Inquiry service
        /// </summary>
        /// <param name="inquiryRepository"></param>
        /// <param name="callerService"></param>
        public InquiryService(IRepository<Inquiry, TenantContext> inquiryRepository,IStudentService studentService, ICallerService callerService)
            : base(inquiryRepository, callerService)
        {
             _studentService = studentService;
        }
        #endregion

        #region Get Methods
        /// <summary>
        /// Get list of the Inquiry
        /// </summary>
        /// <param name="filter">Object of the filter Inquiry</param>
        /// <returns>List of the Inquiry matching filter</returns>
        public override async Task<Result<Inquiry>> GetListAsync(InquiryFilter filter)
        {
            IQueryable<Inquiry> query = (await GetAll())
                .Filter<Inquiry, InquiryFilter>(filter, WhereFilter)
                .Contains<Inquiry>(filter, WhereContains)
                .Sort<Inquiry>(filter);

            if (filter.EducationYearId.HasValue)
            {
                query = query.Where(x => x.EducationYearId == filter.EducationYearId);
            }

            return new Result<Inquiry>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<Inquiry>(filter));
        }

        /// <summary>
        /// Get all Inquiry records
        /// </summary>
        /// <returns>IQueryable of Inquiry</returns>
        public override async Task<IQueryable<Inquiry>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.Inquiry
                    .Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter Inquiry based on keyword
        /// </summary>
        /// <param name="query">IQueryable of Inquiry</param>
        /// <param name="k">Search keyword</param>
        /// <returns>Filtered IQueryable of Inquiry</returns>
        public override IQueryable<Inquiry> WhereContains(IQueryable<Inquiry> query, string k)
        {
            return query.Where(x => (
                x.FirstName!.Contains(k) || x.LastName!.Contains(k) || x.MiddleName!.Contains(k) || x.Phone!.Contains(k)
            ));
        }
        #endregion

        #region Validation
        /// <summary>
        /// Validate entity before create
        /// </summary>
        /// <param name="model">Inquiry model</param>
        public override void ValidateAdd(Inquiry model)
        {
            base.ValidateAdd(model);
            CheckForDuplicateInStudent(model).Wait();
        }

        /// <summary>
        /// Check if an Inquiry already exists in the Student table based on email or phone
        /// </summary>
        /// <param name="inquiry">The inquiry entity</param>
        /// <exception cref="ValidationException">Throws an error if a duplicate is found</exception>
        private async Task CheckForDuplicateInStudent(Inquiry inquiry)
        {
            IQueryable<Student> allStudents = (await _studentService.GetAllStudentsByTenantId(_callerService.TenantId)).AsQueryable();

            // Check for duplicate Email
            bool isDuplicateEmail = allStudents.Any(s => s.Email != null && s.Email.Equals(inquiry.Email));
            if (isDuplicateEmail)
            {
                throw new ValidationException(Message.DuplicatePersonalEmail);
            }

            // Check for duplicate Phone
            bool isDuplicatePhone = allStudents.Any(s => s.Phone1 != null && s.Phone1.Equals(inquiry.Phone));
            if (isDuplicatePhone)
            {
                throw new ValidationException(Message.DuplicatePhone);
            }
        }
        #endregion
    }
}