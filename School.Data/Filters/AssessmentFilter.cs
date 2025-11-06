// <copyright file="AssessmentFilter.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>01-08-2024</date>
// <summary>Assessment subject result external fields</summary>

namespace School.Data.Filters
{
    public class AssessmentFilter : Filter
    {
        public Guid? AssessmentId { get; set; }
        public Guid? StudentId { get; set; }
        public Guid? SubjectId { get; set; }
        public Guid? ClassId { get; set; }
        public Guid? EducationYearId { get; set; }
        public Guid? ClassShiftLinkId { get; set; }
        public Guid? ExamTypeId { get; set; }
    }
}
