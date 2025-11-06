// <copyright file="MenuTemplatePageLinkVm.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>06-05-2025</date>
// <summary>Represents a record of menu template page link.</summary>

using School.Data.Entities;

namespace School.Data.ViewModels
{
    public class MenuTemplatePageLinkVm
    {
        public Guid MenuTemplateId { get; set; }
        public List<MenuTemplatePageLinkPermissionVm>? MenuTemplatePageLinkAdd { get; set; }
        public List<MenuTemplatePageLinkPermissionVm>? MenuTemplatePageLinkEdit { get; set; }
    }
    public class MenuTemplatePageLinkPermissionVm : MenuTemplatePageLink
    {
        public List<MenuTemplateActionPermission>? MenuTemplateActionPermission { get; set; }
        public List<MenuTemplateComponentPermission>? MenuTemplateComponentPermission { get; set; }
    }
}
