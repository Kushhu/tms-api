// <copyright file="NotificationConfigRoleLink.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Yash</author>
// <date>06-02-2025</date>
// <summary>Notification config Role link </summary>

using System.ComponentModel.DataAnnotations;

namespace School.Data.Entities
{
    public class NotificationConfigRoleLink : ActiveCreateDeleteUpdate
    {
        [Required]
        public Guid NotificationConfigId { get; set; }
        [Required]
        public string? Role { get; set; }
    }
}
