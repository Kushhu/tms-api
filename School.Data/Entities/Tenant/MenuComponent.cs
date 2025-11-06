// <copyright file="MenuComponent.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Yash</author>
// <date>14-10-2024</date>
// <summary>Represents a stream.</summary>

using System.ComponentModel.DataAnnotations;

namespace School.Data.Entities
{
    public class MenuComponent : ActiveCreateDeleteUpdate
    {
        [Required, Length(1, 30), StringLength(30)]
        public string? Name { get; set; }
        [Required, Length(5, 5), StringLength(5)]
        public string? Code { get; set; }
    }
}
