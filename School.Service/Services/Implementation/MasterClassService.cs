// <copyright file="MasterClassService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>30-06-2024</date>
// <summary>Implementation of master class operation</summary>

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
    /// <summary>
    /// Implementation of the master class Service
    /// </summary>
    public class MasterClassService : VmService<MasterClass, MasterClass, Filter, Result<MasterClass>>, IMasterClassService
    {
        #region 'Constructor'
        /// <summary>
        /// Constructor of the MasterClassService
        /// </summary>
        /// <param name="masterclassRepository"></param>
        /// <param name="callerService"></param>
        public MasterClassService(IRepository<MasterClass, TenantContext> masterclassRepository, ICallerService callerService)
            : base(masterclassRepository, callerService)
        {

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the master class
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the master class matching filter</returns>
        public override async Task<Result<MasterClass>> GetListAsync(Filter filter)
        {
            IQueryable<MasterClass> query = (await GetAll())
                                                .Contains<MasterClass>(filter, WhereContains)
                                                .Sort<MasterClass>(filter);

            return new Result<MasterClass>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<MasterClass>(filter));
        }

        /// <summary>
        /// Get Master Class
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<MasterClass>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.MasterClass.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter Master Class
        /// </summary>
        /// <param name="query">IQueryable<MasterClass></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<MasterClass> WhereContains(IQueryable<MasterClass> query, string k)
        {
            return query.Where(x => (
                x.Name!.Contains(k) 
            ));
        }

        /// <summary>
        /// Get student list based on class id
        /// </summary>
        /// <param name="classId">classId<Student></param>
        /// <returns>List of students data</returns>
        public async Task<Response<List<Student>>> GetStudenstById(Guid classId)
        {
            if (classId == Guid.Empty)
            {
                throw new ArgumentNullException(nameof(classId));
            }

            List<Student> students = await _repository.DbContext.Student
                                        .Where(e => e.ClassId == classId && !e.IsDeleted)
                                        .ToListAsync();

            return new Response<List<Student>>(Status.Succeeded, System.Net.HttpStatusCode.OK, students);
        }
        #endregion
    }
}
