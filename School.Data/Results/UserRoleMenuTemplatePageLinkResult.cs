// <copyright file="UserRoleMenuTemplatePageLinkResult.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2025 All Rights Reserved
// </copyright>
// <author>Yash</author>
// <date>26-03-2025</date>
// <summary>Represents a record of user role menu template page link result.</summary>

using School.Data.Entities;

namespace School.Data.Results
{
    public class UserRoleMenuTemplatePageLinkResult
    {
        public List<MenuTemplateCategory>? Menu { get; set; }
    }

    public class MenuTemplateCategory : MenuTemplatePageLink
    {
        public List<MenuTemplatePageLinkWithPermissionResult>? Pages { get; set; }
        public List<MenuTemplateActionPermission>? ActionPermissions { get; set; }
        public List<MenuTemplateComponentPermission>? ComponentPermissions { get; set; }

        public MenuTemplateCategory(MenuTemplatePageLink menuTemplatePageLink)
        {
            MenuTemplateId = menuTemplatePageLink.MenuTemplateId;
            Category = menuTemplatePageLink.Category;
            Label = menuTemplatePageLink.Label;
            PageId = menuTemplatePageLink.PageId;
            ParentId = menuTemplatePageLink.ParentId;
            IsDefault = menuTemplatePageLink.IsDefault;
            Sort = menuTemplatePageLink.Sort;
            TranslationKey = menuTemplatePageLink.TranslationKey;
            Icon = menuTemplatePageLink.Icon;
            Uid = menuTemplatePageLink.Uid;
            TenantId = menuTemplatePageLink.TenantId;
            IsActive = menuTemplatePageLink.IsActive;
            CreatedBy = menuTemplatePageLink.CreatedBy;
            CreatedOn = menuTemplatePageLink.CreatedOn;
            UpdatedBy = menuTemplatePageLink.UpdatedBy;
            UpdatedOn = menuTemplatePageLink.UpdatedOn;
            IsDeleted = menuTemplatePageLink.IsDeleted;
            DeletedOn = menuTemplatePageLink.DeletedOn;
        }
    }
}
