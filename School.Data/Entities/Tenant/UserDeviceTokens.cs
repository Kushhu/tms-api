// <copyright file="UserDeviceTokens.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>03-01-2025</date>
// <summary>User wise divice token - entity</summary>

using System.ComponentModel.DataAnnotations;

namespace School.Data.Entities
{
    public class UserDeviceTokens : ActiveCreateDeleteUpdate
    {
        [Required]
        public Guid UserId { get; set; }

        [Required]
        public string? DeviceToken { get; set; }

        public string? DeviceType { get; set; }
        public string? DeviceId { get; set; }
    }
}
