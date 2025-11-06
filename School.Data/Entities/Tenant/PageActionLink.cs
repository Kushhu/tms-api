// <copyright file="PageActionLink.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>06-03-2025</date>
// <summary>Represents a page ction link.</summary>

namespace School.Data.Entities
{
    public class PageActionLink : ActiveCreateDeleteUpdate
    {
        public Guid PageId { get; set; }
        public Guid ActionId { get; set; }
    }
}
