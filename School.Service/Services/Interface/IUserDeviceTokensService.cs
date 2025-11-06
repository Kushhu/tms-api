// <copyright file="IUserDeviceTokensService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>03-01-2023</date>
// <summary>Interface for user device controller</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Responses;
using School.Data.Results;

namespace School.Tenant.Service.Services.Interface
{
    public interface IUserDeviceTokensService : IVmService<UserDeviceTokens, UserDeviceTokens, Filter, Result<UserDeviceTokens>>
    {
        Task<Response<UserDeviceTokens>> DeleteUserDeviceToken(string token);
    }
}
