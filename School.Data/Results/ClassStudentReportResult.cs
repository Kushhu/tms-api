// <copyright file="ClassStudentReportResult.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>16-12-2024</date>
// <summary>Class student report external fields</summary>

using School.Data.Entities;

namespace School.Data.Results
{
    /// <summary>
    /// Represents a detailed class fee report result including external fields.
    /// </summary>
    public class ClassStudentReportResult : ClassStudentLink
    {
        public string? Student { get; set; }
        public string? Class { get; set; }
        public string? Shift { get; set; }
        public string? Section { get; set; }
        public string? ProfileUrl { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public Guid? GenderId { get; set; }
        public DateTime AdmissionDate { get; set; }
        public ClassStudentReportResult(ClassStudentLink item, Student student,
            Class classEntity,
            Shift shift, Section section)
        {
            ClassId = item.ClassId;
            ClassShiftLinkId = item.ClassShiftLinkId;
            StudentId = item.StudentId;
            Uid = item.Uid;
            TenantId = item.TenantId;
            CreatedBy = item.CreatedBy;
            CreatedOn = item.CreatedOn;
            UpdatedBy = item.UpdatedBy;
            UpdatedOn = item.UpdatedOn;
            IsActive = item.IsActive;
            EducationYearId = item.EducationYearId;
            Student = string.IsNullOrWhiteSpace(student.FirstName) && string.IsNullOrWhiteSpace(student.LastName)
                ? string.Empty
                : $"{student.FirstName} {student.LastName}".Trim();
            ProfileUrl = student.ProfileUrl;
            Class = classEntity.Name ?? string.Empty;
            Shift = shift != null ? (shift.Name ?? string.Empty) : string.Empty;
            Section = section.Name ?? string.Empty;
            Email = student.Email;
            Phone = student.Phone1;
            GenderId = student.GenderId;
            AdmissionDate = student.AdmissionDate;
        }
    }
}
