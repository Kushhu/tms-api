// <copyright file="StudentDocument.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>20-06-2024</date>
// <summary>Student document entity</summary>

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;

namespace School.Data.Entities
{
    public class StudentDocument : ActiveCreateDeleteUpdate
    {
        public Guid StudentId { get; set; }

        [Length(12, 16), StringLength(16)]
        public string? AadhaarNo { get; set; }
        
        public string? AadharFrontUrl { get; set; }

        [NotMapped]
        public IFormFile? AadharFront { get; set; }

        public string? AadharBackUrl { get; set; } 
        
        [NotMapped]
        public IFormFile? AadharBack { get; set; }
    }
}
