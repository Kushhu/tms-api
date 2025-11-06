// <copyright file="Section.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>27-07-2024</date>
// <summary>Represents a Section record.</summary>

using System.ComponentModel.DataAnnotations;

namespace School.Data.Entities
{
    public class Section : ActiveCreateDeleteUpdate
    {
        [Required]
        public string? Name { get; set; }
    }
}
