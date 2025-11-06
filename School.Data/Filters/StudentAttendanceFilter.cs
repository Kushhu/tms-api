// <copyright file="StudentAttendanceFilter.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Kushagra</author>
// <date>13-02-2025</date>
// <summary>student attendance filter</summary>

using School.Data.Enums;

namespace School.Data.Filters
{
    public class StudentAttendanceFilter : Filter
    {
        public Guid? StudentId { get; set; }
        public StudentAttendanceStatus Status { get; set; }

    }
}
