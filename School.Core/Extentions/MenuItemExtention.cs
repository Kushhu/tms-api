// <copyright file="MenuItemExtention.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Yash</author>
// <date>07-10-2024</date>
// <summary>Create list using extention method</summary>

using School.Data.Entities;

namespace School.Core.Extentions
{
    /// <summary>
    /// Menu Item class
    /// </summary>
    public static class MenuItemExtention
    {
        /// <summary>
        /// Get Menu Item list
        /// </summary>
        public static List<MenuItem> ToMenuItem(this IEnumerable<MenuItem> menuItems)
        {
            return menuItems.Select(cst => new MenuItem
            {
                Uid = cst.Uid,
                CreatedBy = cst.CreatedBy,
                CreatedOn = cst.CreatedOn,
                UpdatedOn = cst.UpdatedOn,
                UpdatedBy = cst.UpdatedBy,
                TenantId = cst.TenantId,
                IsDeleted = cst.IsDeleted,
                DeletedOn = cst.DeletedOn,
                MenuId = cst.MenuId,
                Name = cst.Name,
                Label = cst.Label,
                Icon = cst.Icon,
                Url = cst.Url,
                Code = cst.Code,
                Sort = cst.Sort
            }).ToList();
        }
    }
}