// <copyright file="SchoolBiometric.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Prerak</author>
// <date>24-01-2025</date>
// <summary>SchoolBiometric.</summary>

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace School.Data.Entities
{
    public class SchoolBiometric : ActiveCreateDeleteUpdate
    {
        [Required]
        public string? ApiKey { get; set; }
        [Required]
        public string? FaceRecognitionApiUrl { get; set; }
        [Required]
        public double DetProbThreshold { get; set; }
        [Required]
        public double Limit { get; set; }
        [Required]
        public double SimilarityThreshold { get; set; }
        [Required]
        public string? KeyName { get; set; }
        [NotMapped]
        public Guid SchoolId { get; set; }
    }
}


