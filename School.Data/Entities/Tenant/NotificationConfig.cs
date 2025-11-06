// <copyright file="NotificationConfig.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>07-01-2025</date>
// <summary>Notification config master</summary>

using System.ComponentModel.DataAnnotations;

namespace School.Data.Entities
{
    public class NotificationConfig : ActiveCreateDeleteUpdate
    {
        [Required, Length(2, 100), StringLength(100)]
        public string? Name { get; set; }
        [Required, StringLength(3)]
        public string? Code { get; set; }
        [Required]
        public bool IsDefault { get; set; }
    }
}
