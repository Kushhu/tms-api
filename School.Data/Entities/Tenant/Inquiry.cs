// <copyright file="Inquiry.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Hiren</author>
// <date>18-03-2025</date>
// <summary>Represents an Inquiry class.</summary>

using Microsoft.AspNetCore.Http;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace School.Data.Entities
{
    public class Inquiry : ActiveCreateDeleteUpdate
    {
        [Required, StringLength(100), Length(2, 100)]
        public string? FirstName { get; set; } 

        [Required,StringLength(100), Length(1, 100)]
        public string? MiddleName { get; set; }

        [Required, StringLength(100), Length(1, 100)]
        public string? LastName { get; set; } 

        [Required,Length(0, 10), StringLength(10)]
        public string? Phone { get; set; }

        [Required,EmailAddress, StringLength(255), Length(5, 100)]
        public string? Email { get; set; } 

        public Guid? ClassId { get; set; }

        [StringLength(100), Length(1, 100)]
        public string? PreviousSchool { get; set; } 

        [StringLength(20), Length(1, 20)]
        public string? PreviousClass { get; set; }

        [Required]
        public Guid EducationYearId { get; set; }

        public string? CurrentAddressLine1 { get; set; }
        public string? CurrentAddressLine2 { get; set; }

        [StringLength(15), Length(1, 15)]
        public string? CurrentCountry { get; set; }

        [StringLength(15), Length(1, 15)]
        public string? CurrentState { get; set; }

        [StringLength(15), Length(1, 15)]
        public string? CurrentDistrict { get; set; }

        [StringLength(15), Length(1, 15)]
        public string? CurrentCity { get; set; }

        [StringLength(6), Length(6, 6)]
        public string? CurrentPin { get; set; }
        public bool IsCurrentIsPermanent { get; set; }
        public string? PermanentAddressLine1 { get; set; }
        public string? PermanentAddressLine2 { get; set; }

        [StringLength(15), Length(1, 15)]
        public string? PermanentCountry { get; set; }

        [StringLength(15), Length(1, 15)]
        public string? PermanentState { get; set; }

        [StringLength(15), Length(1, 15)]
        public string? PermanentDistrict { get; set; }

        [StringLength(15), Length(1, 15)]
        public string? PermanentCity { get; set; }

        [StringLength(6), Length(6, 6)]
        public string? PermanentPin { get; set; }

        [Required]
        public DateTime DateOfBirth { get; set; }

        [Required]
        public Guid? GenderId { get; set; }

    }
}