// <copyright file="ClassAttendanceReportResult.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>16-12-2024</date>
// <summary>Class attendance report external fields</summary>

using School.Data.Entities;

namespace School.Data.Results
{
    /// <summary>
    /// Represents a detailed class attendance report result including external fields.
    /// </summary>
    public class ClassAttendanceReportResult : SessionAttendance
    {
        public string? Student { get; set; }
        public string? Class { get; set; }
        public string? Shift { get; set; }
        public string? Section { get; set; }
        public Guid? SubjectId { get; set; }
        public string? ProfileUrl { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? StartTime { get; set; }
        public string? EndTime { get; set; }

        public ClassAttendanceReportResult(SessionAttendance item, string? student, string? email, string? phone,
            string? className, string? shift, string? section, string url, ClassSessionDayLink? sessionDayLink)
        {
            DateTime = item.DateTime;
            SessionId = item.SessionId;
            TeacherId = item.TeacherId;
            StudentId = item.StudentId;
            Attendance = item.Attendance;
            Uid = item.Uid;
            TenantId = item.TenantId;
            CreatedBy = item.CreatedBy;
            CreatedOn = item.CreatedOn;
            UpdatedBy = item.UpdatedBy;
            UpdatedOn = item.UpdatedOn;
            IsActive = item.IsActive;
            Student = student ?? string.Empty;
            Class = className ?? string.Empty;
            Shift = shift ?? string.Empty;
            Section = section ?? string.Empty;
            SubjectId = sessionDayLink != null ? sessionDayLink.SubjectId : null;
            ProfileUrl = url ?? url;
            Email = email ?? string.Empty;
            Phone = phone ?? string.Empty;
            StartTime = sessionDayLink != null ? sessionDayLink!.StartTime : string.Empty;
            EndTime = sessionDayLink != null ? sessionDayLink!.EndTime: string.Empty;
        }
    }
}
