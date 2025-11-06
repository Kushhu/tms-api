// <copyright file="LeaveType.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>02-09-2024</date>
// <summary>Represents a LeaveType class.</summary>

using System.ComponentModel.DataAnnotations;

namespace School.Data.Entities
{
    public class LeaveType : ActiveCreateDeleteUpdate
    {
        [Required, StringLength(50), Length(3, 50)]
        public string? Name { get; set; }

        [Required, StringLength(3), Length(3, 5)]
        public string? Code { get; set; }

        public int Count { get; set; }
        public Guid? GenderId { get; set; }
        public Guid DurationId { get; set; }
        public int Occurrence { get; set; }

    }
}
