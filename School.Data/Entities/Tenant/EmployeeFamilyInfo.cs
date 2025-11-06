// <copyright file="EmployeeFamilyInfo.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>10-06-2024</date>
// <summary>Represents a record of employee family information.</summary>

using System.ComponentModel.DataAnnotations;

namespace School.Data.Entities
{
    public class EmployeeFamilyInfo : ActiveCreateDeleteUpdate
    {
        public Guid EmployeeId { get; set; }

        [Required, StringLength(255), Length(3, 255)]
        public string? Name { get; set; }

        public Guid RelationId { get; set; }

        public string? Education { get; set; }

        public string? ContactNumber { get; set; }
    }
}
