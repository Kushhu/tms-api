// <copyright file="NotificationConfigVm.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Yash</author>
// <date>06-02-2025</date>
// <summary>Represents a record of notification config.</summary>

using School.Data.Entities;

namespace School.Data.ViewModels
{
    public class NotificationConfigVm : NotificationConfig
    {
        public IEnumerable<NotificationConfigRoleLink>? LinkedRoles {  get; set; }   
    }
}
