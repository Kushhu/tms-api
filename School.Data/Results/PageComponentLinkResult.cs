// <copyright file="PageComponentLinkResult.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>06-03-2025</date>
// <summary>Represents a record of page component link result.</summary>

using School.Data.Entities;

namespace School.Data.Results
{
    public class PageComponentLinkResult : Page
    {
        public List<PageComponentLink>? PageComponentLink { get; set; }

        public PageComponentLinkResult(Page item)
        {
            Name = item.Name;
            Label = item.Label;
            Url = item.Url;
            Icon = item.Icon;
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
}
