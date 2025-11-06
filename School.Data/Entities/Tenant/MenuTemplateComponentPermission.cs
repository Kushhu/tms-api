// <copyright file="MenuTemplateComponentPermission.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>07-03-2025</date>
// <summary>Represents a menu template component permission.</summary>

namespace School.Data.Entities
{
    public class MenuTemplateComponentPermission : ActiveCreateDeleteUpdate
    {
        public Guid MenuTemplatePageLinkId { get; set; }

        public Guid ComponentId { get; set; }

        public Guid RoleId { get; set; }    

        public string? ComponentCode { get; set; }

        public bool PermissionAllow { get; set; }
    }
}
