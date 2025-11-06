// <copyright file="ClassStudent.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>24-07-2024</date>
// <summary>Represents a record of class student.</summary>

namespace School.Data.Entities
{
    public class ClassStudent : ActiveCreateDeleteUpdate
    {
        public Guid ClassId { get; set; }

        public Guid EducationYearId { get; set; }

        public Guid ClassShiftLinkId { get; set; }
    }
}
