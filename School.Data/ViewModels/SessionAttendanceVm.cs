// <copyright file="SessionAttendanceVm.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>05-08-2024</date>
// <summary>Represents a record of session attendance.</summary>

using School.Data.Entities;

namespace School.Data.ViewModels
{
    public class SessionAttendanceVm
    {
        public DateTime DateTime { get; set; }
        public Guid SessionId { get; set; }
        public Guid TeacherId { get; set; }
        public IEnumerable<SessionAttendance>? Attendance { get; set; }
    }
}
