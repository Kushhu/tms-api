// <copyright file="StudentAttendanceResult.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>05-09-2024</date>
// <summary>StudentAttendanceResult result external fields</summary>

using School.Data.Enums;

namespace School.Data.Results
{
    public class StudentAttendanceResult
    {
        public Guid StudentId { get; set; }
        public List<AttendanceDetail> AttendanceDetails { get; set; } = new List<AttendanceDetail>();
        public int PresentCount { get; set; }
        public int AbsentCount { get; set; }
        public int LeaveCount { get; set; }
        public int Holidays { get; set; }
    }

    public class AttendanceDetail
    {
        public DateTime Date { get; set; }
        public string? DayOfWeek { get; set; }
        public AttendanceStatus AttendanceStatus { get; set; }
    }


}
