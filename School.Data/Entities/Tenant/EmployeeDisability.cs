// <copyright file="EmployeeDisability.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Prerak</author>
// <date>20-09-2024</date>
// <summary>Employee disability entity</summary>


using System.ComponentModel.DataAnnotations;

namespace School.Data.Entities
{
    public class EmployeeDisability : ActiveCreateDeleteUpdate
    {
        public Guid EmployeeId { get; set; }

        public bool IsDisabled { get; set; }

        public string? Disability {  get; set; }

        public string? MajorIllness { get; set; }
        
        public string? Allergy {  get; set; }

        public string? IdentificationMark { get; set; }

        public string? FamilyDoctorName { get; set; }

        public string? FamilyDoctorPhone { get; set; }

    }
}
