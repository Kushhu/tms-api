// <copyright file="MenuTemplateActionPermission.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>07-03-2025</date>
// <summary>Represents a menu template action permission.</summary>

namespace School.Data.Entities
{
    public class MenuTemplateActionPermission : ActiveCreateDeleteUpdate
    {
        public Guid MenuTemplatePageLinkId { get; set; }

        public Guid ActionId { get; set; }

        public Guid RoleId { get; set; }

        public string? ActionCode { get; set; }

        public bool PermissionAllow { get; set; }
    }
}
