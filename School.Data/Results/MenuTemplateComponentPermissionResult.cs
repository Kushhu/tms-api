// <copyright file="MenuTemplateComponentPermissionResult.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>10-03-2025</date>
// <summary>Represents a record of menu template component permission result.</summary>

using School.Data.Entities;

namespace School.Data.Results
{

    public class MenuTemplateComponentPermissionResult : MenuTemplatePageLink
    {
        public List<MenuTemplateComponentPermission>? MenuTemplateComponentPermission { get; set; }

        public MenuTemplateComponentPermissionResult(MenuTemplatePageLink item)
        {
            Label = item.Label;
            PageId = item.PageId;
            ParentId = item.ParentId;
            Category = item.Category;
            MenuTemplateId = item.MenuTemplateId;
            Uid = item.Uid;
            TenantId = item.TenantId;
            IsActive = item.IsActive;
            CreatedBy = item.CreatedBy;
            CreatedOn = item.CreatedOn;
            UpdatedBy = item.UpdatedBy;
            UpdatedOn = item.UpdatedOn;
            IsDeleted = item.IsDeleted;
            DeletedOn = item.DeletedOn;
        }
    }
}
