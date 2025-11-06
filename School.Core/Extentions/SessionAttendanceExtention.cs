// <copyright file="SessionAttendanceExtention.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>05-08-2024</date>
// <summary>Create list using extention method</summary>

using School.Data.Entities;

namespace School.Core.Extentions
{
    /// <summary>
    /// Class Session attendance class
    /// </summary>
    public static class SessionAttendanceExtention
    {
        /// <summary>
        /// Get class session attendance list
        /// </summary>
        public static List<SessionAttendance> ToClassSessionAttendanceList(this IQueryable<SessionAttendance> query)
        {
            return query.Select(csl => new SessionAttendance
            {
                Uid = csl.Uid,
                CreatedBy = csl.CreatedBy,
                CreatedOn = csl.CreatedOn,
                UpdatedOn = csl.UpdatedOn,
                UpdatedBy = csl.UpdatedBy,
                TenantId = csl.TenantId,
                IsDeleted = csl.IsDeleted,
                DeletedOn = csl.DeletedOn,
                DateTime = csl.DateTime,
                SessionId = csl.SessionId,
                TeacherId = csl.TeacherId,
                StudentId = csl.StudentId,
                Attendance = csl.Attendance
            }).ToList();
        }
    }
}
