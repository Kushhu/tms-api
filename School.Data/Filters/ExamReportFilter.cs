// <copyright file="ExamReportFilter.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Kushagra</author>
// <date>1-12-2024</date>
// <summary>Represents a exam report filter.</summary>

namespace School.Data.Filters
{
    public class ExamReportFilter : Filter
    {
        public string? FilterType { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public Guid? AssesmentId { get; set; }
        public Guid? SubjectId { get; set; }
        public Guid? ClassId { get; set; }
        public Guid? EducationYearId { get; set; }
        public Guid? ClassShiftLinkId { get; set; }
    }
}
