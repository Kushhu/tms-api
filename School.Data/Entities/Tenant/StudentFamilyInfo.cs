// <copyright file="StudentFamilyInfo.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Prerak</author>
// <date>20-09-2024</date>
// <summary>Represents a record of student family information.</summary>

using System.ComponentModel.DataAnnotations;

namespace School.Data.Entities
{
    public class StudentFamilyInfo : ActiveCreateDeleteUpdate
    {
        public Guid StudentId { get; set; }

        [Required ,StringLength(255) ,Length(3,255)]
        public string? Name { get; set; }

        public Guid RelationId { get; set; }

        public string? Education {  get; set; }

        public string? ContactNumber {  get; set; }

    }
}
