// <copyright file="ThemeComponentLinkVm.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>08-08-2024</date>
// <summary>Represents a record of theme component link.</summary>

using School.Data.Entities;

namespace School.Data.ViewModels
{
    public class ThemeComponentLinkVm: Themes
    {
        public IEnumerable<ThemeComponentLink>? ThemeComponents { get; set; }
    }
}
