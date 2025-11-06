// <copyright file="StudentAttendance.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>05-02-2024</date>
// <summary>Represents a record of student attendance.</summary>

namespace School.Data.Entities
{
    public class StudentAttendance : ActiveCreateDeleteUpdate
    {
        public DateTime TimeStamp { get; set; }
        public Boolean Punch { get; set; }
        public Guid InfoId { get; set; }
        public string? InfoCode { get; set; }

    }

}
