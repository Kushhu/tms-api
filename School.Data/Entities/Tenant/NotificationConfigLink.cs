// <copyright file="NotificationConfigLink.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>07-01-2025</date>
// <summary>Notification config link </summary>

using System.ComponentModel.DataAnnotations;

namespace School.Data.Entities
{
    public class NotificationConfigLink : ActiveCreateDeleteUpdate
    {
        [Required]
        public Guid UserId { get; set; }

        [Required]
        public Guid NotificationId { get; set; }
        public bool IsNotificationAllow { get; set; }
    }
}
