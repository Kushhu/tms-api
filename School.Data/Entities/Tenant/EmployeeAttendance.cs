// <copyright file="EmployeeAttendance.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>24-09-2024</date>
// <summary>Represents a record of employee attendance.</summary>

namespace School.Data.Entities
{
    public class EmployeeAttendance : ActiveCreateDeleteUpdate
    {
        public Guid? EmployeeId { get; set; }
        public DateTime TimeStamp { get; set; }
        public Boolean Punch { get; set; }

    }
}
