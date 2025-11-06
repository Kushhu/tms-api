// <copyright file="PageActionLinkResult.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>06-03-2025</date>
// <summary>Represents a record of menu template page link result.</summary>

using School.Data.Entities;
using School.Data.ViewModels;
using System.Xml.Linq;

namespace School.Data.Results
{
    public class MenuTemplatePageLinkResult : MenuTemplates
    {
        public List<MenuTemplatePageLinkWithPermissionResult>? MenuTemplatePageLink { get; set; }

        public MenuTemplatePageLinkResult(MenuTemplates item)
        {
            Name = item.Name;
            Code = item.Code;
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

    public class MenuTemplatePageLinkWithPermissionResult : MenuTemplatePageLink
    {
        public List<MenuTemplateActionPermission>? MenuTemplateActionPermission { get; set; }
        public List<MenuTemplateComponentPermission>? MenuTemplateComponentPermission { get; set; }

        public MenuTemplatePageLinkWithPermissionResult(MenuTemplatePageLink menuItemComponentLink)
        {
            MenuTemplateId = menuItemComponentLink.MenuTemplateId;
            Category = menuItemComponentLink.Category;
            Label = menuItemComponentLink.Label;
            PageId = menuItemComponentLink.PageId;
            ParentId = menuItemComponentLink.ParentId;
            IsDefault = menuItemComponentLink.IsDefault;
            Sort = menuItemComponentLink.Sort;
            TranslationKey = menuItemComponentLink.TranslationKey;
            Icon = menuItemComponentLink.Icon;
            Uid = menuItemComponentLink.Uid;
            TenantId = menuItemComponentLink.TenantId;
            IsActive = menuItemComponentLink.IsActive;
            CreatedBy = menuItemComponentLink.CreatedBy;
            CreatedOn = menuItemComponentLink.CreatedOn;
            UpdatedBy = menuItemComponentLink.UpdatedBy;
            UpdatedOn = menuItemComponentLink.UpdatedOn;
            IsDeleted = menuItemComponentLink.IsDeleted;
            DeletedOn = menuItemComponentLink.DeletedOn;
        }
    }
}
