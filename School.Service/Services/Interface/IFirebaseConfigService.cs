// <copyright file="IFirebaseConfigService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>13-02-2025</date>
// <summary>Interface for firebase config controller</summary>

using School.Data.Models;
using School.Data.Responses;

namespace School.Tenant.Service.Services.Interface
{
    public interface IFirebaseConfigService 
    {
        Response<FirebaseConfig> GetFirebaseConfig();
    }
}
