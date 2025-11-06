// <copyright file="IStudentDashboardService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Prerak</author>
// <date>19-12-2024</date>
// <summary>Implementation of student dashboard operation</summary>

using School.Data.Filters;
using School.Data.Responses;
using School.Data.Results;

namespace School.Tenant.Service.Services.Interface
{
    public interface IStudentDashboardService
    {
        Task<Response<StudentAttendanceResult>> GetStudentAttendanceCounts(Guid educationYearId, int monthId,Guid? studentId);
        Task<Response<StudentCountResult>> GetCounts(Guid educationYearId);
        Task<Response<Result<ClassFeeReportReult>>> GetStudentFees(Guid educationYearId);
        Task<Response<Result<AssessmentResult>>>  GetStudentExam(Guid educationYearId);
        Task<Result<ClassSessionResult>> GetStudentSession(Guid educationYearId);
        Task<Response<Result<StudentExamReportResult>>> GetStudentExamReportWithStatus(StudentExamReportFilter filter);
        Task<Response<StudentSubjectWiseResult>> GetStudentSubjectAttendanceCounts(Guid educationYearId, int monthId); 
    }
}
