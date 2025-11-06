// <copyright file="SchoolDashboardCount.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>17-09-2024</date>
// <summary>School dashboard counts</summary>
using School.Data.Entities;
using System;

namespace School.Data.Results
{
    public class SchoolDashboardCount
    {
        public int Student { get; set; }
        public int Employee { get; set; }
        public int Class { get; set; }
        public int Assessments { get; set; }

        public int School { get; set; }

        public int ReportingCount { get; set; }
    }

        public class EmployeeAttendanceResult 
    {
        public string? Name{ get; set; }
        public Guid EmployeeId { get; set; }
        public DateTime Date { get; set; }
        public int Status { get; set; }
        public EmployeeAttendanceResult(Employee employee, DateTime date, int status)
        {
            Name = employee.FirstName + " " + employee.LastName;
            EmployeeId = employee.Uid;
            Date = date;
            Status = status;
            
        }
    }
}
