// <copyright file="ClassSessionVm.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Ruchit</author>
// <date>30-06-2024</date>
// <summary>Represents a record of class sessions.</summary>

using School.Data.Entities;

namespace School.Data.ViewModels
{
    public class ClassSessionVm
    {
        public Guid? Uid { get; set; }
        public string? Name { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public Guid ClassId { get; set; }
        public Guid EducationYearId { get; set; }
        public Guid ClassShiftLinkId { get; set; }
        public IEnumerable<ClassSessionDayLink>? Sessions { get; set; }
    }
}
