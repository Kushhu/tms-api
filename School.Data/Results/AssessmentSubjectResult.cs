// <copyright file="AssessmentSubjectResult.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>01-08-2024</date>
// <summary>Assessment subject result external fields</summary>

using School.Data.Entities;

namespace School.Data.Results
{
    public class AssessmentSubjectResult
    {
        public List<AssessmentSubjectLink>? Subjects { get; set; }
    }
}
