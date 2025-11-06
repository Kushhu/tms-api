// <copyright file="ILocationService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>05-02-2025</date>
// <summary>Interface for face recognition</summary>

using School.Data.ViewModels;

namespace School.Tenant.Service.Services.Interface
{
    public interface IRecognitionService
    {
        public Task<HttpResponseMessage> Recognize(StudentAttendanceVm model);
        public Task<T?> DeserializeResponse<T>(HttpResponseMessage response);
    }
}
