// <copyright file="PageComponentLinkVm.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>06-05-2025</date>
// <summary>Represents a record of page component link.</summary>

using School.Data.Entities;

namespace School.Data.ViewModels
{
    public class PageComponentLinkVm
    {
        public Guid PageId { get; set; }
        public List<PageComponentLink>? PageComponentLink { get; set; }
    }
}
