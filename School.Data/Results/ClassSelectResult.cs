// <copyright file="ClassSelectResult.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>24-12-2024</date>
// <summary>Get all class shift and section combimation of edycation year</summary>

using School.Data.Entities;

namespace School.Data.Results
{
    public class ClassSelectResult
    {
        public List<ClassSelection>? ClassSelection { get; set; }
    }

    public class ClassSelection
    {
        public string? Name { get; set; }
        public Guid ClassId { get; set; }
        public Guid ShiftId { get; set; }
        public Guid SectionId { get; set; }
        public Guid ClassShiftLinkId { get; set; }
        public ClassSelection(ClassShiftLink classShift, Class classes, Section section)
        {
            Name = classes.Name + " " + section.Name;
            ClassId = classes.Uid;
            SectionId = section.Uid;
            ClassShiftLinkId = classShift.Uid;
        }
    }
}
