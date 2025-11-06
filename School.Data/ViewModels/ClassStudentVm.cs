// <copyright file="ClassStudentVm.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>24-07-2024</date>
// <summary>Represents a record of class student.</summary>

using School.Data.Entities;

namespace School.Data.ViewModels
{
    public class ClassStudentVm
    {
        public int _classStudentService;

        public Guid ClassId { get; set; }
        public Guid EducationYearId { get; set; }
        public Guid ClassShiftLinkId { get; set; }
        public IEnumerable<ClassStudentLink>? Students { get; set; }
    }
}
