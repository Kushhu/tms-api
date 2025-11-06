// <copyright file="PublicHolidays.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>10-09-2024</date>
// <summary>Represents a holiday class.</summary>

using System.ComponentModel.DataAnnotations;

namespace School.Data.Entities
{
    public class PublicHolidays : ActiveCreateDeleteUpdate
    {
        [Required]
        public string? Title { get; set; }
        [Required]
        public DateTime Date { get; set; }
        [Required]
        public string? Day { get; set; }
    }
}
