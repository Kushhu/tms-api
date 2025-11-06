// <copyright file="StudentPreviousSchool.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>20-06-2024</date>
// <summary>Student previus school entity</summary>

using System.ComponentModel.DataAnnotations;

namespace School.Data.Entities
{
    public class StudentPreviousSchool : ActiveCreateDeleteUpdate
    {
        public Guid StudentId { get; set; }

        [StringLength(100), Length(2, 100)]
        public string? School { get; set; }

        [StringLength(100), Length(2, 100)]
        public string? PreviousStudentId { get; set; }

        [StringLength(20), Length(2, 20)]
        public string? Class { get; set; }

        [StringLength(15), Length(10, 15)]
        public string? Phone1 { get; set; }

        [StringLength(15), Length(10, 15)]
        public string? Phone2 { get; set; }

        [EmailAddress, StringLength(255), Length(5, 255)]
        public string? Email { get; set; }
        public string? Address1 { get; set; }
        public string? Address2 { get; set; }

        [StringLength(7), Length(1, 7)]
        public string? Country { get; set; }

        [StringLength(15), Length(1, 15)]
        public string? State { get; set; }

        [StringLength(15), Length(1, 15)]
        public string? District { get; set; }

        [StringLength(15), Length(1, 15)]
        public string? City { get; set; }

        [StringLength(15), Length(1, 15)]
        public string? Village { get; set; }

        [StringLength(6), Length(6, 6)]
        public string? Pin { get; set; }

    }
}
