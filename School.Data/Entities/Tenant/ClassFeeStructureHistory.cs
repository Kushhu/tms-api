// <copyright file="ClassFeeStructureHistory.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>10-06-2024</date>
// <summary>Represents a historical record of class fee structures.</summary>

using System.ComponentModel.DataAnnotations;

namespace School.Data.Entities
{
    public class ClassFeeStructureHistory : ActiveCreateDeleteUpdate
    {
        public Guid ClassId { get; set; }

        [Required, StringLength(50), Length(3, 50)]
        public string? Name { get; set; }

        public decimal Amount { get; set; }

        public Guid ClassFeeStructureId { get; set; }

        public Guid ClassFeeId { get; set; }
    }
}
