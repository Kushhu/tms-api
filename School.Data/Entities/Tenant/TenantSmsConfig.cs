// <copyright file="TenantSmsConfig.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Yash</author>
// <date>20-0-2024</date>
// <summary>Represents a Tenant SMS Config.</summary>

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace School.Data.Entities
{
    public class TenantSmsConfig : ActiveCreateDeleteUpdate
    {
        [Required]
        public string? ApiUrl { get; set; }
        [Required]
        public string? AuthKey { get; set; }
        [NotMapped]
        public Guid SchoolId { get; set; }
    }
}
