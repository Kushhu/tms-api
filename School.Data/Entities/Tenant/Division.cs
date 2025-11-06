// <copyright file="Division.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>15-07-2024</date>
// <summary>Represents a fee mode record.</summary>

using System.ComponentModel.DataAnnotations;

namespace School.Data.Entities
{
    public class Division : ActiveCreateDeleteUpdate
    {
        [Required, Length(1, 100), StringLength(100)]
        public string? Name { get; set; }
    }
}
