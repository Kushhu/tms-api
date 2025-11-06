// <copyright file="StudentSubjectResult.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2025 All Rights Reserved
// </copyright>
// <author>Yash</author>
// <date>22-04-2025</date>
// <summary>Students subjects result</summary>

using School.Data.Entities;

namespace School.Data.Results
{
    public class StudentSubjectResult
    {
        public IEnumerable<Subject> Subjects { get; set; } = [];
    }
}
