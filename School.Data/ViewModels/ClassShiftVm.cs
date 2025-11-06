// <copyright file="ClassShiftVm.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Ruchit</author>
// <date>27-07-2024</date>
// <summary>Represents a record of class shift.</summary>

using School.Data.Entities;

namespace School.Data.ViewModels
{
    public class ClassShiftVm
    {
        public Guid ClassId { get; set; }
        public Guid EducationYearId { get; set; }
        public IEnumerable<ClassShiftLink>? ShiftLink { get; set; }
    }
}
