// <copyright file="AssessmentResulyAddedResult.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Yash</author>
// <date>06-02-2024</date>
// <summary>Notification Config result link external fields</summary>

using School.Data.Entities;

namespace School.Data.Results
{
    public class NotificationConfigResult : NotificationConfig
    {
        public List<NotificationConfigRoleLink>? LinkedRoles { get; set; }

        public NotificationConfigResult(NotificationConfig entity) 
        {
            Uid = entity.Uid;
            CreatedBy = entity.CreatedBy;
            CreatedOn = entity.CreatedOn;
            UpdatedOn = entity.UpdatedOn;
            UpdatedBy = entity.UpdatedBy;
            TenantId = entity.TenantId;
            IsDeleted = entity.IsDeleted;
            IsActive = entity.IsActive;
            DeletedOn = entity.DeletedOn;
            IsDefault = entity.IsDefault;
            Name = entity.Name;
            Code = entity.Code;
            Name = entity.Name;
        }
    }
}
