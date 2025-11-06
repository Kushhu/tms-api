// <copyright file="Policies.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>06-08-2024</date>
// <summary>Represents a policy record.</summary>

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace School.Data.Entities
{
    public class Policies : ActiveCreateDeleteUpdate
    {
        [Required, MaxLength(50)]
        public string? Name { get; set; }
        [Required]
        public DateTime EffectiveDate { get; set; }
        [Required]
        public string? Description { get; set; }
        [NotMapped]
        public bool? IsDownload { get; set; }
    }
}
