// <copyright file="ThemeComponentLinkExtention.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>01-08-2024</date>
// <summary>Create list using extention method</summary>

using School.Data.Entities;

namespace School.Core.Extentions
{
    /// <summary>
    /// Theme component Link class
    /// </summary>
    public static class ThemeComponentLinkExtention
    {
        /// <summary>
        /// Get theme component link list
        /// </summary>
        public static List<ThemeComponentLink> ToThemeComponentLinkList(this IEnumerable<ThemeComponentLink> query)
        {
            return query.Select(cst => new ThemeComponentLink
            {
                Uid = cst.Uid,
                CreatedBy = cst.CreatedBy,
                CreatedOn = cst.CreatedOn,
                UpdatedOn = cst.UpdatedOn,
                UpdatedBy = cst.UpdatedBy,
                TenantId = cst.TenantId,
                IsDeleted = cst.IsDeleted,
                DeletedOn = cst.DeletedOn,
                ThemeId = cst.ThemeId,
                ThemeComponentId = cst.ThemeComponentId,
                Value = cst.Value,
            }).ToList();
        }
    }
}
