// <copyright file="AssessmentSubjectVm.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Ruchit</author>
// <date>23-06-2024</date>
// <summary>Represents a record of class subject.</summary>

using School.Data.Entities;

namespace School.Data.ViewModels
{
    public class AssessmentSubjectVm
    {
        public Guid AssessmentId { get; set; }
        public IEnumerable<AssessmentSubjectLink>? Subjects { get; set; }
    }
}
