// <copyright file="StudentDisability.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>20-06-2024</date>
// <summary>Student disability entity</summary>

using System.ComponentModel.DataAnnotations;

namespace School.Data.Entities
{
    public class StudentDisability : ActiveCreateDeleteUpdate
    {
        public Guid StudentId { get; set; }
        public bool IsDisabled { get; set; }
        public string? Disability { get; set; }
        public string? MajorIllness { get; set; }
        public string? Allergy { get; set; }
        public string? IdentificationMark { get; set; }
        public string? FamilyDoctorName { get; set; }
        public string? FamilyDoctorPhone { get; set; }

    }
}
