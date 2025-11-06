// <copyright file="Brand.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Prerak</author>
// <date>14-10-2024</date>
// <summary>Represents a Brand record.</summary>

using System.ComponentModel.DataAnnotations;

namespace School.Data.Entities
{
    public class Brand : ActiveCreateDeleteUpdate
    {
        [Required, Length(1, 30), StringLength(30)]
        public string? Name { get; set; }

        [Required, Length(1, 30), StringLength(30)]
        public string? Description { get; set; }
    }
}