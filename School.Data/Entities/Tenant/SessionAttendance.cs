// <copyright file="SessionAttendance.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>10-06-2024</date>
// <summary>Represents a record of session attendance.</summary>

using School.Data.Enums;

namespace School.Data.Entities
{
    public class SessionAttendance : ActiveCreateDeleteUpdate
    {
        public DateTime DateTime { get; set; }

        public Guid SessionId { get; set; }

        public Guid StudentId { get; set; }

        public Guid TeacherId { get; set; }

        public AttendanceStatus Attendance { get; set; }
    }
}
