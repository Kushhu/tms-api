// <copyright file="IMailConfigsService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>03-09-2024</date>
// <summary>Interface for mail config controller</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Helpers;
using School.Data.Results;

namespace School.Tenant.Service.Services.Interface
{
    public interface IMailConfigsService : IVmService<MailConfigs, MailConfigs, Filter, Result<MailConfigs>>
    {
        Task<Smtp> GetSmtp();
    }
}
