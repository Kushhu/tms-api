// <copyright file="Class.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>10-06-2024</date>
// <summary>Represents a class record of class.</summary>

using System.ComponentModel.DataAnnotations;

namespace School.Data.Entities
{
    public class Class : ActiveCreateDeleteUpdate
    {
        [Required, StringLength(50), Length(3, 50)]
        public string? Name { get; set; }

        public Guid? StreamId { get; set; }

        public Guid MediumId { get; set; }

        public Guid DivisionId { get; set; }

        public Guid? MainSubject { get; set; }

        public Guid BoardId { get; set; }

        public Guid SectionId { get; set; }
        

    }
}
