// <copyright file="NotificationConfigLinkVm.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>10-01-2025</date>
// <summary>Represents a record of notification topic link.</summary>

using School.Data.Entities;

namespace School.Data.ViewModels
{
    public class NotificationConfigLinkVm 
    {
        public IEnumerable<NotificationConfigLink>? NotificationConfigLink { get; set; }
    }
}
