
// <copyright file="TaxSlabs.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Kushagra</author>
// <date>25-09-2024</date>
// <summary>Represents a TaxSlabs class.</summary>

using System.ComponentModel.DataAnnotations;

namespace School.Data.Entities
{
    public class TaxSlabs : ActiveCreateDeleteUpdate
    {
        [Required]
        public int MinimumSalary { get; set; }

        [Required]
        public int MaximumSalary { get; set; }
        
        [Required]
        public bool ValueType { get; set; }
        
        [Required]
        public int Value { get; set; }
        
        [Required]
        public Guid FinancialYearId { get; set; }
    }
}
