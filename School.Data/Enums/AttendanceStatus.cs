// <copyright file="AttendanceStatus.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>10-06-2024</date>
// <summary>Represents a attendance.</summary>

namespace School.Data.Enums
{
    public enum AttendanceStatus
    {
        Absent = 0,
        Present = 1,
        Late = 2,
        Excused = 3,
        Leave=4,
        HalfDay=5,
        Pending=6
    }
}
