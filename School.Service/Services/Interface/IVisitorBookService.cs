// <copyright file="IVisitorBookService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Hiren</author>
// <date>17-12-2024</date>
// <summary>Interface for Visitor controller</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Responses;
using School.Data.Results;

namespace School.Tenant.Service.Services.Interface
{
    public interface IVisitorBookService : IVmService<VisitorBook, VisitorBook, VisitorBookFilter, Result<VisitorBook>>
    {

        /// <summary>
        /// Processes an uploaded Excel file and adds visitor records.
        /// </summary>
        /// <param name="file">Excel file</param>
        /// <returns>Response containing success status and updated visitor list</returns>
        Task<Response<List<VisitorBook>>> ProcessExcelFileAsync(List<VisitorBook> data);
    }
}

