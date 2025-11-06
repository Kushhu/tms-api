// <copyright file="EmployeeReportResult.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>19-11-2024</date>
// <summary>class session list result external fields</summary>

using School.Data.Entities;

namespace School.Data.Results
{
    public class EmployeeReportSessionResult : ClassSessionDayLink
    {
        public string? ClassName { get; set; }
        public string? SubjectName { get; set; }
        public EmployeeReportSessionResult(ClassSessionDayLink link, string className, string subjectName)
        {
            ClassSessionId = link.ClassSessionId;
            TeacherId = link.TeacherId;
            Day = link.Day;
            StartTime = link.StartTime;
            EndTime = link.EndTime;
            Uid = link.Uid;
            SubjectId = link.SubjectId;
            TenantId = link.TenantId;
            ClassName = className;
            SubjectName = subjectName;
        }
    }
}