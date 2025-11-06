// <copyright file="IPdfService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Prerak</author>
// <date>22-02-2025</date>
// <summary>Interface for pdf controller</summary>
using School.Data.Results;

namespace School.Tenant.Service.Services.Interface
{
    public interface IPdfService
    {
        byte[] GenerateFeeReceiptPdf(StudentFeeResult studentFeeResult, string schoolName);
    }
}
