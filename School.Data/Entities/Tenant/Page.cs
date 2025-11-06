// <copyright file="Page.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>05-03-2025</date>
// <summary>Represents a Page menu.</summary>

using System.ComponentModel.DataAnnotations;

namespace School.Data.Entities
{
    public class Page : ActiveCreateDeleteUpdate
    {
        [Required, Length(2, 50), StringLength(50)]
        public string? Name { get; set; }
        [Required, Length(2, 50), StringLength(50)]
        public string? Label { get; set; }
        public string? Icon { get; set; }
        public string? Url { get; set; }
        public string? Code { get; set; }
        [Required]
        public int Sort { get; set; }
        public bool IsDefault { get; set; }
    }
}
