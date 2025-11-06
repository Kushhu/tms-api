// <copyright file="ClassFilter.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>26-07-2024</date>
// <summary>Class subject result external fields</summary>

namespace School.Data.Filters
{
    public class ClassFilter : Filter
    {
        public Guid? ClassId { get; set; }
        public Guid? EducationYearId { get; set; }
        public Guid? ClassSessionId { get; set; }
        public Guid? ClassShiftLinkId { get; set; }
        public Guid? StudentId { get; set; }
        public Guid? SectionId { get; set; }
        public Guid? TeacherId { get; set; }
        public DateTime? Date { get; set; }
    }
}
