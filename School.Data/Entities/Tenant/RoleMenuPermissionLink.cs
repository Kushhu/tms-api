// <copyright file="RoleMenuPermissionLink.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>14-10-2024</date>
// <summary>Represents a role menu permission link record.</summary>

namespace School.Data.Entities
{
    public class RoleMenuPermissionLink : ActiveCreateDeleteUpdate
    {
        public Guid RoleId { get; set; }
        public Guid MenuId { get; set; }
        public Guid MenuItemId { get; set; }
        public bool IsFull { get; set; }
        public bool IsView { get; set; }
        public bool IsAdd { get; set; }
        public bool IsEdit { get; set; }
        public bool IsDelete { get; set; }

    }
}
