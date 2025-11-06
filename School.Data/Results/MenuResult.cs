// <copyright file="MenuResult.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Yash</author>
// <date>07-10-2024</date>
// <summary>Menu result result external fields</summary>

using School.Data.Entities;

namespace School.Data.Results
{
    public class MenuResult : Menu
    {
        public List<MenuItem>? MenuItems { get; set; }
        public MenuResult(Menu entity)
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
            Label = entity.Label;
            Url = entity.Url;
            Icon = entity.Icon;
            IsCkickable = entity.IsCkickable;
            IsDefault = entity.IsDefault;
            Sort = entity.Sort;
        }
    }
}
