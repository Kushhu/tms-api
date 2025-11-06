// <copyright file="ThemeComponent.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>02-07-2024</date>
// <summary>Represents a theme component class.</summary>

using System.ComponentModel.DataAnnotations;

namespace School.Data.Entities
{
    public class ThemeComponent : ActiveCreateDeleteUpdate
    {
        [Required, StringLength(10), Length(3, 10)]
        public string? Name { get; set; }

        [Required, StringLength(5), Length(5, 5)]
        public string? Code { get; set; }
    }
}