// <copyright file="StudentExcelInputVm.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Prerak</author>
// <date>12-03-2025</date>
namespace School.Data.ViewModels
{
    public class StudentExcelInputVm
    {
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string? LastName { get; set; }
        public DateTime AdmissionDate { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string? Email { get; set; }
        public string? Phone1 { get; set; }
    }
}
