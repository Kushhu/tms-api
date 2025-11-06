// <copyright file="MenuItem.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Yash</author>
// <date>07-09-2024</date>
// <summary>Represents a stream.</summary>

using System.ComponentModel.DataAnnotations;

namespace School.Data.Entities
{
    public class MenuItem : ActiveCreateDeleteUpdate
    {
        [Required, Length(3, 100), StringLength(100)]
        public string? Name { get; set; }
        [Required, Length(3, 100), StringLength(100)]
        public string? Label { get; set; }
        [Length(3, 100), StringLength(100)]
        public string? Icon { get; set; }
        [Required, Length(3, 100), StringLength(100)]
        public string? Url { get; set; }
        [Required, Length(3, 3), StringLength(3)]
        public string? Code { get; set; }
        public int Sort { get; set; }
        public Guid MenuId { get; set; }
    }
}
