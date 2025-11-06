
// <copyright file="Salary.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Kushagra</author>
// <date>25-09-2024</date>
// <summary>Represents a Salary class.</summary>

using System.ComponentModel.DataAnnotations;

namespace School.Data.Entities
{
    public class SalaryHistory : ActiveCreateDeleteUpdate
    {
        [Required]
        public Guid EmployeeId { get; set; }

        [Required]
        public string? Basic { get; set; }

        [Required]
        public Guid EducationYearId { get; set; }
    }
}
