// <copyright file="Assessment.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>22-07-2024</date>
// <summary>Represents a assessment subject link class.</summary>

namespace School.Data.Entities
{
    public class AssessmentSubjectLink : ActiveCreateDeleteUpdate
    {
        public Guid AssessmentId { get; set; }
        public DateTime Date { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public Guid SubjectId { get; set; }
        public decimal TotalMarks { get; set; }
        public decimal CutoffMarks { get; set; }
        public string? Status { get; set;}
    }
}
