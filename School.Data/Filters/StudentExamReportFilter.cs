// <copyright file="StudentExamReportFilter.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>04-04-2025</date>
// <summary>student exam report filter</summary>

namespace School.Data.Filters
{
    public class StudentExamReportFilter : Filter
    {
        public Guid EducationYearId { get; set; }
        public Guid? StudentId { get; set; }
        public int? Month { get; set; }
        public string? ExamStatus { get; set; }
        public string? ResultStatus { get; set; }
        public DateTime? ExamDate { get; set; }
        public Guid? ClassId { get; set; }
        public Guid? ClassShiftLinkId { get; set; }
        public Guid? AssesmentId { get; set; }
    }
}
