// <copyright file="PageActionLinkVm.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>06-05-2025</date>
// <summary>Represents a record of page action link.</summary>

using School.Data.Entities;

namespace School.Data.ViewModels
{
    public class PageActionLinkVm
    {
        public Guid PageId { get; set; }
        public List<PageActionLink>? PageActionLink { get; set; }
    }
}
