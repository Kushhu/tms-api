// <copyright file="AssessmentResultLink.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>08-08-2024</date>
// <summary>Represents a assessment result link class.</summary>

using School.Data.Enums;

namespace School.Data.Entities
{
    public class AssessmentResultLink : ActiveCreateDeleteUpdate
    {
        public Guid AssessmentId { get; set; }
        public Guid AssessmentSubjectLinkId { get; set; }
        public Guid ClassId { get; set; }
        public Guid StudentId { get; set; }
        public Guid SubjectId { get; set; }
        public AttendanceStatus Attendance { get; set; }
        public decimal? ObtainMarks { get; set; }
    }
}
