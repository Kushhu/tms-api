// <copyright file="ClassSession.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>10-06-2024</date>
// <summary>Represents a sessions record of class.</summary>

using System.ComponentModel.DataAnnotations;

namespace School.Data.Entities
{
    public class ClassSession : ActiveCreateDeleteUpdate
    {
        [Required, StringLength(500), Length(3, 500)]
        public string? Name { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public Guid ClassId { get; set; }

        public Guid EducationYearId { get; set; }

        public Guid ClassShiftLinkId { get; set; }
    }
}
