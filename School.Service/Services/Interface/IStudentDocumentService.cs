// <copyright file="IStudentDocumentService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>20-06-2024</date>
// <summary>Interface for student document controller</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Responses;
using School.Data.Results;

namespace School.Tenant.Service.Services.Interface
{
    public interface IStudentDocumentService : IVmService<StudentDocument, StudentDocument, Filter, Result<StudentDocument>>
    {
        Task<Response<StudentDocument>> GetDocumentById(Guid studentId);
    }
}
