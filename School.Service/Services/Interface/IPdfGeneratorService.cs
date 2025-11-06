// <copyright file="IPdfGeneratorService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2025 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>16-04-2025</date>
// <summary>Interface for pdf generator</summary>

using School.Data.Results;

namespace School.Tenant.Service.Services.Interface
{
    public interface IPdfGeneratorService
    {
        byte[] GeneratePdf(StudentFeeResult model, string schoolName);
    }
}
