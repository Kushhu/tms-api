// <copyright file="EmployeeEmergencyContact.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>10-06-2024</date>
// <summary>Represents a record of employee emergency contact.</summary>

using System.ComponentModel.DataAnnotations;

namespace School.Data.Entities
{
    public class EmployeeEmergencyContact : ActiveCreateDeleteUpdate
    {
        public Guid EmployeeId { get; set; }

        [Required, StringLength(255), Length(3, 255)]
        public string? Name { get; set; }

        public Guid RelationId { get; set; }

        public string? Contact { get; set; }

        public string? Email { get; set; }
    }
}
