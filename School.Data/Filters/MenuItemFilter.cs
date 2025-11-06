// <copyright file="MenuItemFilter.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Yash</author>
// <date>15-10-2024</date>
// <summary></summary>

namespace School.Data.Filters
{
    public class MenuItemFilter : Filter
    {
        public Guid? MenuId { get; set; }
        public Guid? MenuItemId { get; set; }
    }
}
