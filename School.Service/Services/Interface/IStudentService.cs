// <copyright file="StudentService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>10-06-2024</date>
// <summary>Interface for student controller</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Responses;
using School.Data.Results;
using School.Data.ViewModels;

namespace School.Tenant.Service.Services.Interface
{
    public interface IStudentService : IVmService<Student, Student, StudentFilter, Result<Student>>
    {
        Task<Response> GetStudentDetail(Guid studentId);
        Task<Response<Result<Student>>> getUnlinkedStudentsWithClass(ClassFilter filter);
        Task<Response<Result<StudentFeeResult>>> GetStudentFeeDetail(StudentFeeFilter filter);
        Task<Response<Result<Student>>> GetBySchoolId(UserFilter filter);
        Task<Response> GetIdCardDetails(Guid id, string type);
        Task<Response> getAllStudentIdCardDetails(Filter filter);
        Task<Response> getAllEmployeeIdCardDetails(Filter filter);
        Task<Response> getAllVisitorIdCardDetails(Filter filter);
        Task<Response<Result<Student>>> getAllLinkedStudents(ClassFilter filter);
        Task<Response<List<Student>>> ProcessStudentExcelFileAsync(List<StudentExcelInputVm> data);
        Task<List<Student>> GetAllStudentsByTenantId(Guid tenantId);
        Task<Response<Result<StudentClassDetailResult>>> GetStudentClassDetail(Guid studentId);
        Task<Response<Result<StudentSubjectResult>>> GetStudentSubjects(ClassFilter filter);
    }
}