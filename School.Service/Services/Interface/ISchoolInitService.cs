// <copyright file="ISchoolInitService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Prerak</author>
// <date>27-12-2024</date>

using School.Data.Responses;
using School.Data.ViewModels;

namespace School.Tenant.Service.Services.Interface
{
    public interface ISchoolInitService
    {
        /// <summary>
        /// Generates a random school and saves it to the database.
        /// </summary>
        /// <returns>A response containing the generated school.</returns>
        Task<Response> GenerateRandomSchool(SchoolInitVm schoolInit);

        /// <summary>
        /// Checks if all master fields are filled for the logged-in admin.
        /// </summary>
        /// <returns>A response indicating if all required fields are filled.</returns>
        Task<Response> CheckMasterFields();
    }
}
