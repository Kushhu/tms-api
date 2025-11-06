// <copyright file="Board.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>06-08-2024</date>
// <summary>Represents a board record.</summary>

using System.ComponentModel.DataAnnotations;

namespace School.Data.Entities
{
    public class Board : ActiveCreateDeleteUpdate
    {
        [Required, Length(1, 100), StringLength(100)]
        public string? Name { get; set; }
    }
}
