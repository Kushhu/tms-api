// <copyright file="FirebaseConfigService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>13-02-2025</date>
// <summary>Implementation of firebase config interface</summary>

using Microsoft.Extensions.Configuration;
using School.Data.Constants;
using School.Data.Models;
using School.Data.Responses;
using School.Tenant.Service.Services.Interface;

namespace School.Tenant.Service.Services.Implementation
{
    /// <summary>
    /// Implementation of the firebase config interface
    /// </summary>
    public class FirebaseConfigService : IFirebaseConfigService
    {
        #region 'Declaration'
        private readonly IConfiguration _configService;
        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the FirebaseConfigsService
        /// </summary>
        /// <param name="firebaseConfigRepository"></param>
        /// <param name="callerService"></param>
        public FirebaseConfigService(IConfiguration configService)
        {
            _configService = configService;
        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get firebase configuration
        /// </summary>
        public Response<FirebaseConfig> GetFirebaseConfig()
        {
            FirebaseConfig config = new FirebaseConfig()
            {
                ApiKey = _configService.GetSection("FirebaseConfig:apiKey").Value,
                AuthDomain = _configService.GetSection("FirebaseConfig:authDomain").Value,
                ProjectId = _configService.GetSection("FirebaseConfig:projectId").Value,
                StorageBucket = _configService.GetSection("FirebaseConfig:storageBucket").Value,
                MessagingSenderId = _configService.GetSection("FirebaseConfig:messagingSenderId").Value,
                AppId = _configService.GetSection("FirebaseConfig:appId").Value,
                MeasurementId = _configService.GetSection("FirebaseConfig:measurementId").Value,
                VapidKey = _configService.GetSection("FirebaseConfig:vapidKey").Value
            };

            return new Response<FirebaseConfig>(Status.Succeeded, System.Net.HttpStatusCode.OK, config);
        }
        #endregion
    }
}
