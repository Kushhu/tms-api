// <copyright file="ClassSubject.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>10-06-2024</date>
// <summary>Represents a record of class subject.</summary>

namespace School.Data.Entities
{
    public class ClassShiftLink : ActiveCreateDeleteUpdate
    {
        public Guid? ShiftId { get; set; }
        public Guid SectionId { get; set; }
        public Guid TeacherId { get; set; }
        public Guid ClassShiftId { get; set; }
    }
}
