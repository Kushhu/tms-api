// <copyright file="MailConfigs.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>03-09-2024</date>
// <summary>Represents a MailConfigs class.</summary>

using System.ComponentModel.DataAnnotations;

namespace School.Data.Entities
{
    public class MailConfigs : ActiveCreateDeleteUpdate
    {
        [Required]
        public string? Name { get; set; }
        [Required]
        public string? Code { get; set; }
        [Required]
        public string? Value { get; set; }
        [Required]
        public string? Description { get; set; }
    }
}
