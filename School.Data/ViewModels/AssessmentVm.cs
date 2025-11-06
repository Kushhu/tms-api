// <copyright file="ClassSubjectVm.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Ruchit</author>
// <date>23-06-2024</date>
// <summary>Represents a record of class subject.</summary>

using School.Data.Entities;

namespace School.Data.ViewModels
{
    public class AssessmentVm
    {
        public int _assessmentService;

        public string? Name {  get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public Guid ClassId { get; set; }
        public Guid EducationYearId { get; set; }
        public Guid ClassShiftLinkId { get; set; }
        public IEnumerable<AssessmentSubjectLink>? Subjects { get; set; }
    }
}
