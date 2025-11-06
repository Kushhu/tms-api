// <copyright file="IEmployeeAttendanceService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>05-02-2025</date>
// <summary>Interface for student attendance controller</summary>

using KW.FaceAuth.Models;
using Microsoft.AspNetCore.Mvc;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Responses;
using School.Data.Results;
using School.Data.ViewModels;

namespace School.Tenant.Service.Services.Interface
{
    public interface IStudentAttendanceService : IVmService<StudentAttendance, StudentAttendance, StudentAttendanceFilter, Result<StudentAttendance>>
    {
        public Task<Response<StudentFaceDetactionResult>> StudentRecognition(FaceRecognitionRequest model);
    }
}
