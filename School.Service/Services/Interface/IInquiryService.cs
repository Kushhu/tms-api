// <copyright file="InquiryService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Hiren</author>
// <date>18-03-2025</date>
// <summary>Interface for Inquiry controller</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Responses;
using School.Data.Results;

namespace School.Tenant.Service.Services.Interface
{
    public interface IInquiryService : IVmService<Inquiry, Inquiry, InquiryFilter, Result<Inquiry>>
    {
    }
}