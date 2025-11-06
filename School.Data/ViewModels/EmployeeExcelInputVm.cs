// <copyright file="EmployeeExcelInputVm.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Prerak</author>
// <date>12-03-2025</date>
namespace School.Data.ViewModels
{
    public class EmployeeExcelInputVm
    {
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string? LastName { get; set; }
        public string? WorkEmail { get; set; }
        public string? Phone1 { get; set; }
        public Guid GenderId { get; set; }
    }
}
