// <copyright file="MenuItemComponentLinkVm.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Yash</author>
// <date>16-10-2024</date>
// <summary>Represents a record of menu item component link.</summary>

using School.Data.Entities;

namespace School.Data.ViewModels
{
    public class MenuItemComponentLinkVm
    {
        public Guid MenuItemId { get; set; }
        public List<MenuItemComponentLink>? Components { get; set; }
    }
}
