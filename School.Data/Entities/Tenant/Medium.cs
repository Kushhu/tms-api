// <copyright file="Medium.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>18-06-2024</date>
// <summary>Represents a stream.</summary>

using System.ComponentModel.DataAnnotations;

namespace School.Data.Entities
{
    public class Medium : ActiveCreateDeleteUpdate
    {
        [Required, Length(2, 50), StringLength(50)]
        public string? Name { get; set; }
    }
}
