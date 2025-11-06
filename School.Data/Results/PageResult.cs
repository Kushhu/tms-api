// <copyright file="PageResult.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Yash</author>
// <date>11-3-2024</date>
// <summary>Page result result external fields</summary>

using School.Data.Entities;

namespace School.Data.Results
{
    public class PageResult : Page
    {
        public List<PageActionLink>? PageActionLinks { get; set; }
        public List<PageComponentLink>? PageComponentLinks { get; set; }
        public PageResult(Page entity)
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
            IsDefault = entity.IsDefault;
            Sort = entity.Sort;
        }
    }
}
