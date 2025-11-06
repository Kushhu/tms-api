// <copyright file="TenantSmsConfig.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Yash</author>
// <date>20-0-2024</date>
// <summary>Represents a Linked Tenant SMS Config Templates Result.</summary>

using School.Data.Entities;

namespace School.Data.Results
{
    public class TenantSmsConfigLinkResult : TenantSmsConfig
    {
        public List<SmsConfigTemplateLink>? SmsConfigTemplates { get; set; }
        public TenantSmsConfigLinkResult(TenantSmsConfig entity)
        {
            Uid = entity.Uid;
            CreatedBy = entity.CreatedBy;
            CreatedOn = entity.CreatedOn;
            UpdatedOn = entity.UpdatedOn;
            UpdatedBy = entity.UpdatedBy;
            TenantId = entity.TenantId;
            IsDeleted = entity.IsDeleted;
            DeletedOn = entity.DeletedOn;
            ApiUrl = entity.ApiUrl;
            AuthKey = entity.AuthKey;
        }
    }
}
