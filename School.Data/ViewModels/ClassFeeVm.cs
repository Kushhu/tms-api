// <copyright file="ClassFeeVm.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Ruchit</author>
// <date>23-06-2024</date>
// <summary>Represents a record of class fee.</summary>

using School.Data.Entities;

namespace School.Data.ViewModels
{
    public class ClassFeeVm
    {
        public int _classFeeService;

        public Guid ClassId { get; set; }
        public Guid EducationYearId { get; set; }
        public Guid ClassShiftLinkId { get; set; }
        public string? Name { get; set; }
        public IEnumerable<ClassFeeStructure>? FeeComponents { get; set; }
    }
}
