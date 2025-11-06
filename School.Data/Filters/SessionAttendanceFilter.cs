// <copyright file="SessionAttendanceFilter.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>05-08-2024</date>
// <summary>Session attendance result external fields</summary>

namespace School.Data.Filters
{
    public class SessionAttendanceFilter : Filter
    {
        public DateTime? DateTime { get; set; }
        public Guid? SessionId { get; set; }

        public Guid? TeacherId { get; set; }
    }
}
