// <copyright file="Assessment.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>22-07-2024</date>
// <summary>Represents a assessment class.</summary>

using System.ComponentModel.DataAnnotations;

namespace School.Data.Entities
{
    public class Assessment : ActiveCreateDeleteUpdate
    {
        [Required]
        public string? Name { get; set; }
        [Required]
        public DateTime StartDate { get; set; }
        [Required]
        public DateTime EndDate { get; set; }
        [Required]
        public Guid ClassId { get; set; }
        [Required]
        public Guid EducationYearId { get; set; }
        [Required]
        public Guid ClassShiftLinkId { get; set; }
        public Guid? ExamTypeId { get; set; }
    }
}
