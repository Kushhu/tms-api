// <copyright file="FinancialYear.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Kushagra</author>
// <date>08-10-2024</date>
// <summary>Represents a FinancialYear.</summary>

using System.ComponentModel.DataAnnotations;

namespace School.Data.Entities
{
    public class FinancialYear : ActiveCreateDeleteUpdate
    {
        [Required, Length(2, 100), StringLength(100)]
        public string? Name { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }
    }
}
