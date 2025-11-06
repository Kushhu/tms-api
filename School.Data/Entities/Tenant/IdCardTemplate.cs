// <copyright file="IdCardTemplate.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Hiren</author>
// <date>06-03-2025</date>
// <summary>Represents a IdCardTemplate record.</summary>

using System.ComponentModel.DataAnnotations;

namespace School.Data.Entities
{
    public class IdCardTemplate : ActiveCreateDeleteUpdate
    {
        [Required, Length(2, 50), StringLength(50)]
        public string? Name { get; set; }

        [Required, Length(2, 50), StringLength(50)]
        public string? Value { get; set; }

        [Required, Length(3, 3), StringLength(3)]
        public string? UserCode { get; set; }

    }
}
