// <copyright file="VisitorbookService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Hiren</author>
// <date>17-12-2024</date>
// <summary>Implementation of Visitor Book interface</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Queries;
using School.Data.Results;
using School.DB.Context;
using School.JWT;
using School.Repository;
using School.Tenant.Service.Services.Interface;
using School.Data.Responses;
using School.Data.Constants;

namespace School.Tenant.Service.Services.Implementation
{
    /// <summary>
    /// Implementation of the visitor book interface
    /// </summary>
    public class VisitorbookService : VmService<VisitorBook, VisitorBook, VisitorBookFilter, Result<VisitorBook>>, IVisitorBookService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the visitor book service
        /// </summary>
        /// <param name="visitorBookRepository"></param>
        /// <param name="callerService"></param>
        public VisitorbookService(IRepository<VisitorBook, TenantContext> visitorBookRepository, ICallerService callerService)
            : base(visitorBookRepository, callerService)
        {
        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the visitor book
        /// </summary>
        /// <param name="filter">Object of the filter visitor book</param>
        /// <returns>List of the visitor book matching filter</returns>
        public override async Task<Result<VisitorBook>> GetListAsync(VisitorBookFilter filter)
        {
            IQueryable<VisitorBook> query = (await GetAll())
                                                 .Filter<VisitorBook, VisitorBookFilter>(filter, WhereFilter)
                                                 .Contains<VisitorBook>(filter, WhereContains)
                                                 .Sort<VisitorBook>(filter);

            return new Result<VisitorBook>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<VisitorBook>(filter));
        }

        /// <summary>
        /// Get Visitor book
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<VisitorBook>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.VisitorBook
                    .Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter Visitor Book
        /// </summary>
        /// <param name="query">IQueryable<VisitorBook></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<VisitorBook> WhereContains(IQueryable<VisitorBook> query, string k)
        {
            return query.Where(x => (
                x.FirstName!.Contains(k) || x.LastName!.Contains(k) || x.MiddleName!.Contains(k) ||
                x.Email!.Contains(k) || x.ContactNumber!.Contains(k) || x.Purpose!.Contains(k) || x.ToMeet!.Contains(k)
            ));
        }

        /// <summary>
        /// Filter visitor
        /// </summary>
        /// <param name="query">IQueryable<VisitorBook></param>
        /// <param name="filter">Search by date</param>
        /// <returns></returns>
        public override IQueryable<VisitorBook> WhereFilter(IQueryable<VisitorBook> query, VisitorBookFilter filter)
        {
            if (filter.Date.HasValue)
            {
                query = query.Where(v => v.Date.Equals(filter.Date));
            }
            return query;
        }
        #endregion

        #region 'Upload Excel'
        /// <summary>
        /// Processes an uploaded Excel file and adds visitor records.
        /// </summary>
        /// <param name="file">Excel file</param>
        /// <returns>Response message</returns>
        public async Task<Response<List<VisitorBook>>> ProcessExcelFileAsync(List<VisitorBook> data)
        {
            int invalidCount = 0;
            var visitors = new List<VisitorBook>();
            if (data.Count() == 0)
            {
                return new Response<List<VisitorBook>> { IsSuccess = false, Message = Message.EmptyFile, Model = null };
            }

            var existingVisitors = await GetAll().ConfigureAwait(false);
            bool isExistingDataEmpty = !existingVisitors.Any();

            foreach (var visitor in data)
            {

                if (string.IsNullOrEmpty(visitor.FirstName) || string.IsNullOrEmpty(visitor.LastName) ||
                        string.IsNullOrEmpty(visitor.Purpose))
                {
                    invalidCount = invalidCount + 1;
                    continue;
                }

                VisitorBook? isExisting = existingVisitors.Where(e => e.TenantId.Equals(_callerService.TenantId)).FirstOrDefault(v =>
                    v.FirstName == visitor.FirstName &&
                    v.LastName == visitor.LastName &&
                    v.ContactNumber == visitor.ContactNumber
                );

                if (isExistingDataEmpty || isExisting == null)
                {
                    visitors.Add(new VisitorBook
                    {
                        FirstName = visitor.FirstName,
                        MiddleName = visitor.MiddleName,
                        LastName = visitor.LastName,
                        Purpose = visitor.Purpose,
                        Date = visitor.Date,
                        InTime = visitor.InTime,
                        OutTime = visitor.OutTime,
                        ContactNumber = visitor.ContactNumber,
                        CreatedBy = _callerService.UserUid,
                        UpdatedBy = _callerService.UserUid,
                        TenantId = _callerService.TenantId
                    });
                }
            }
            if (visitors.Count > 0)
            {
                await AddVisitorsAsync(visitors);
            }
            string message = invalidCount > 0 ? string.Format(Message.InvalidDataMessage, invalidCount) : Message.AddSuccess;
            var updatedList = await GetAll().ConfigureAwait(false);
            return new Response<List<VisitorBook>>
            {
                IsSuccess = true,
                Message = message,
                Model = updatedList.ToList()
            };
        }

        #endregion

        #region 'Add Visitors'
        /// <summary>
        /// Adds multiple visitor records to the database.
        /// </summary>
        /// <param name="visitors">List of visitors</param>
        public async Task AddVisitorsAsync(List<VisitorBook> visitors)
        {
            if (visitors == null || !visitors.Any())
                throw new ArgumentException(Message.FileUploadFailed);

            foreach (var visitor in visitors)
            {
                await _repository.AddAsync(visitor);
            }
        }
        #endregion
    }
}
