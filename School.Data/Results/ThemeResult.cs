// <copyright file="ThemeResult.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Yash</author>
// <date>18-09-2024</date>
// <summary>Class session result external fields</summary>

using School.Data.Entities;

namespace School.Data.Results
{
    public class ThemeResult : Themes
    {
        public List<ThemeComponentLink>? ThemeComponents { get; set; }
        public ThemeResult(Themes entity)
        {
            Uid = entity.Uid;
            CreatedBy = entity.CreatedBy;
            CreatedOn = entity.CreatedOn;
            UpdatedOn = entity.UpdatedOn;
            UpdatedBy = entity.UpdatedBy;
            TenantId = entity.TenantId;
            IsDeleted = entity.IsDeleted;
            DeletedOn = entity.DeletedOn;
            IsDefault = entity.IsDefault;
            Name = entity.Name;
            Code = entity.Code;
        }
    }
}
