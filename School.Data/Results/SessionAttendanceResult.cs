// <copyright file="SessionAttendanceResult.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>05-08-2024</date>
// <summary>Session attendance result external fields</summary>

using School.Data.Entities;

namespace School.Data.Results
{
    public class SessionAttendanceResult
    {
        public List<SessionAttendance>? Attendances { get; set; }
    }
}
