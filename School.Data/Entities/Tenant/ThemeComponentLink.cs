// <copyright file="ThemeComponentLink.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>02-07-2024</date>
// <summary>Represents a theme component link class.</summary>

using System.ComponentModel.DataAnnotations;

namespace School.Data.Entities
{
    public class ThemeComponentLink : ActiveCreateDeleteUpdate
    {
        public Guid ThemeId { get; set; }

        public Guid ThemeComponentId { get; set; }

        [Required, StringLength(500), Length(5, 500)]
        public string? Value { get; set; }
    }
}
