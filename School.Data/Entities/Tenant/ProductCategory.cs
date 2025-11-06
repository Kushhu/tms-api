// <copyright file="ProductCategory.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Prerak</author>
// <date>15-10-2024</date>
// <summary>Represents a ProductCategory record.</summary>

using System.ComponentModel.DataAnnotations;

namespace School.Data.Entities
{
    public class ProductCategory : ActiveCreateDeleteUpdate
    {
        [Required, Length(1, 30), StringLength(30)]
        public string? Name { get; set; }

        [Required, Length(1, 20), StringLength(20)]
        public string? Code { get; set; }
    }
}
