// <copyright file="ThemeComponentLinkResult.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>08-08-2024</date>
// <summary>Represents a record of theme component link.</summary>

using School.Data.Entities;

namespace School.Data.Results
{
    public class ThemeComponentLinkResult : Themes
    {
        public List<ThemeComponentLink>? Components { get; set; }

        public ThemeComponentLinkResult(Themes item) {
            Name = item.Name;
            Code = item.Code;
            IsDefault = item.IsDefault;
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
