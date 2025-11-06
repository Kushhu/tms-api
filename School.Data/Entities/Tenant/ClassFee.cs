// <copyright file="ClassFee.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>10-06-2024</date>
// <summary>Represents a class fee.</summary>

namespace School.Data.Entities
{
    public class ClassFee : ActiveCreateDeleteUpdate
    {
        public Guid ClassId { get; set; }

        public Guid EducationYearId { get; set; }

        public Guid ClassShiftLinkId { get; set; }

        public string? Name { get; set; }
    }
}
