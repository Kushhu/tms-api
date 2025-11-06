// <copyright file="Notifications.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>07-01-2025</date>
// <summary>Notification</summary>

namespace School.Data.Entities
{
    public class Notifications : ActiveCreateDeleteUpdate
    {
        public Guid UserId { get; set; }
        public string? Title { get; set; }
        public string? Body { get; set; }
        public Guid? NotificationConfigId { get; set; }
        public string? DeviceType { get; set; }
        public bool IsViewed { get; set; }
        public DateTime SentAt { get; set; }
        public DateTime? ReadAt { get; set; }
        public DateTime? ExpiresAt { get; set; }
    }
}
