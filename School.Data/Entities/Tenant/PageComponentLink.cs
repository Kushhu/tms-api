// <copyright file="PageComponentLink.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>06-03-2025</date>
// <summary>Represents a page component link.</summary>

namespace School.Data.Entities
{
    public class PageComponentLink : ActiveCreateDeleteUpdate
    {
        public Guid PageId { get; set; }
        public Guid PageComponentId { get; set; }
    }
}
