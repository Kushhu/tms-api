// <copyright file="Themes.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>02-07-2024</date>
// <summary>Represents a theme class.</summary>

using System.ComponentModel.DataAnnotations;

namespace School.Data.Entities
{
    public class Themes : ActiveCreateDeleteUpdate
    {
        [Required, StringLength(10), Length(3, 10)]
        public string? Name { get; set; }

        [Required, StringLength(6), Length(6, 6)]
        public string? Code { get; set; }

        public bool IsDefault { get; set; }

    }
}