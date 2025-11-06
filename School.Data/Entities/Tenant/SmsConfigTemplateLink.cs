// <copyright file="SmsConfigTemplateLink.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Yash</author>
// <date>20-0-2024</date>
// <summary>Represents a Link Between Tenant SMS Config and Templates.</summary>

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace School.Data.Entities
{
    public class SmsConfigTemplateLink : ActiveCreateDeleteUpdate
    {
        [Required]
        public Guid TenantSmsConfigId { get; set; }
        [Required]
        public string? SenderId { get; set; }
        [Required]
        public string? Name { get; set; }
        [Required]
        public string? TemplateId { get; set; }
        [Required, Length(5, 5), StringLength(5)]
        public string? Code { get; set; }
        [Required]
        public string? TemplateFormat { get; set; }
    }
}
