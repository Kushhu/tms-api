// <copyright file="IdCardTemplateLink.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Hiren</author>
// <date>06-03-2025</date>
// <summary>Represents an IdCardTemplateLink class.</summary>

using System;
using System.ComponentModel.DataAnnotations;

namespace School.Data.Entities
{
    public class IdCardTemplateLink : ActiveCreateDeleteUpdate
    {
        [Required]
        public Guid TemplateId { get; set; }

        [Required]
        public Guid RoleId { get; set; }

        [Required]
        public Guid SchoolId { get; set; }

        [Required]
        public string? TemplateLayout { get; set; }
    }
}
