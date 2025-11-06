// <copyright file="StudentReportFilter.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>10-06-2024</date>
// <summary>Represents a student report filter.</summary>

namespace School.Data.Filters
{
    public class StudentReportFilter : Filter
    {
        public string? FilterType { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public Guid? StudentId { get; set; }
        public Guid? AssesmentId { get; set; }
        public Guid? ClassId { get; set; }
        public Guid? EducationYearId { get; set; }
        public Guid? ClassShiftLinkId { get; set; }
        public Guid? SubjectId { get; set; }
    }
}
