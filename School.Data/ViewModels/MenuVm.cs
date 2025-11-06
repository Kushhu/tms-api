// <copyright file="MenuItemVm.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Yash</author>
// <date>07-10-2024</date>
// <summary>Represents a record of Menu.</summary>

using School.Data.Entities;

namespace School.Data.ViewModels
{
    public class MenuItemVm : Menu
    {
        public IEnumerable<MenuItem>? MenuItems { get; set; }
    }
}
