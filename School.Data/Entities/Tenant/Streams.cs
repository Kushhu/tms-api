// <copyright file="Streams.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>18-06-2024</date>
// <summary>Represents a stream.</summary>

using System.ComponentModel.DataAnnotations;

namespace School.Data.Entities
{
    public class Streams : ActiveCreateDeleteUpdate
    {
        [Required, Length(2, 100), StringLength(100)]
        public string? Name { get; set; }
    }
}
