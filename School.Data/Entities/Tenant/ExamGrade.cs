// <copyright file="ExamGrade.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2025 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>31-03-2025</date>
// <summary>Represents a exam grade record.</summary>

using System.ComponentModel.DataAnnotations;

namespace School.Data.Entities
{
    public class ExamGrade : MasterBase
    {
        [Required]
        public double GPA { get; set; }
        [Required]
        public double? PercentFrom { get; set; }
        [Required]
        public double? PercentTo { get; set; }
        [Required]
        public double? GPAFrom { get; set; }
        [Required]
        public double? GPATo { get; set; }
    }
}
