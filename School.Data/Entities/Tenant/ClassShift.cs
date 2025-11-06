// <copyright file="ClassShift.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>27-07-2024</date>
// <summary>Represents a record of class shift.</summary>

namespace School.Data.Entities
{
    public class ClassShift : ActiveCreateDeleteUpdate
    {
        public Guid ClassId { get; set; }

        public Guid EducationYearId { get; set; }
    }
}
