// <copyright file="MenuItemComponentLink.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Yash</author>
// <date>14-10-2024</date>
// <summary>Represents a stream.</summary>

namespace School.Data.Entities
{
    public class MenuItemComponentLink : ActiveCreateDeleteUpdate
    {
        public Guid MenuItemId { get; set; }
        public Guid MenuComponentId { get; set; }
    }
}
