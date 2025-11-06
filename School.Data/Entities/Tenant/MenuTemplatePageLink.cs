// <copyright file="MenuTemplatePageLink.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>05-03-2025</date>
// <summary>Represents a menu template page link.</summary>

using System.ComponentModel.DataAnnotations;

namespace School.Data.Entities
{
    public class MenuTemplatePageLink : ActiveCreateDeleteUpdate
    {
        public Guid MenuTemplateId { get; set; }

        [Length(2, 50), StringLength(50)]
        public string? Category { get; set; }

        [Length(2, 50), StringLength(50)]
        public string? Label { get; set; }

        public Guid? PageId { get; set; }
        
        public Guid? ParentId { get; set; }

        public int Sort { get; set; }

        public bool IsDefault { get; set; }

        public string? TranslationKey { get; set; }

        public string? Icon { get; set; }
    }
}
