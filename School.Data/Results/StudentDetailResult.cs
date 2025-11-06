// <copyright file="StudentDetailResult.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>06-10-2024</date>
// <summary>Student Detail Result class</summary>

using School.Data.Entities;

namespace School.Data.Results
{
    public class StudentDetailResult : Student
    {
        public string? ClassName { get; set; }
        public string? GuardianFullName { get; set; }
        public string? Relation { get; set; }
        public string? GuardianContact { get; set; }
        public string? Section { get; set; }
        public string? Shift { get; set; }
        public string? Teacher { get; set; }
    }
}
