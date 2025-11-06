// <copyright file="TenantSmsConfigLinkVm.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Yash</author>
// <date>20-02-2024</date>
// <summary>Represents a record of theme component link.</summary>

using School.Data.Entities;

namespace School.Data.ViewModels
{
    public class TenantSmsConfigLinkVm : TenantSmsConfig
    {
        public List<SmsConfigTemplateLink>? SmsConfigTemplates { get; set; }
    }
}
