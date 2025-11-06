// <copyright file="ISchoolBiometricService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Prerak</author>
// <date>24-01-2025</date>
// <summary>Interface for SchoolBiometric controller</summary>


using KW.FaceAuth.Services.Interface;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Responses;
using School.Data.Results;

namespace School.Tenant.Service.Services.Interface
{
    public interface ISchoolBiometricService:IVmService<SchoolBiometric, SchoolBiometric,Filter,Result<SchoolBiometric>>
    {
        Task<Response<SchoolBiometric>> GetBiometricDetailById(Guid schoolId);
        Task<IFaceSubjectService> GetBiometricConfigWithSubject(string subject);
    }
}
