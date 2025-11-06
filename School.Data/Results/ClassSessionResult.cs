// <copyright file="ClassSessionResult.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>30-07-2024</date>
// <summary>Class session result external fields</summary>

using School.Data.Entities;

namespace School.Data.Results
{
    public class ClassSessionResult : ClassSession
    {
        public List<ClassSessionDayLinkRes>? Sessions { get; set; }
        public Guid? ShiftId { get; set; }
        public Guid? SectionId { get; set; }
        public ClassSessionResult(ClassSession entity, Guid? shiftId, Guid? sectionId)
        {
            Uid = entity.Uid;
            CreatedBy = entity.CreatedBy;
            CreatedOn = entity.CreatedOn;
            UpdatedOn = entity.UpdatedOn;
            UpdatedBy = entity.UpdatedBy;
            TenantId = entity.TenantId;
            IsDeleted = entity.IsDeleted;
            DeletedOn = entity.DeletedOn;
            ClassId = entity.ClassId;
            EducationYearId = entity.EducationYearId;
            Name = entity.Name;
            StartDate = entity.StartDate;
            EndDate = entity.EndDate;
            ClassShiftLinkId = entity.ClassShiftLinkId;
            ShiftId = shiftId;
            SectionId = sectionId;
        }
    }

    public class ClassSessionDayLinkRes : ClassSessionDayLink
    {
        public string? Subject { get; set; }
        public string? Teacher { get; set; }

       public ClassSessionDayLinkRes(ClassSessionDayLink csl, Subject? sub, Employee? emp)
        {
            Uid = csl.Uid;
            CreatedBy = csl.CreatedBy;
            CreatedOn = csl.CreatedOn;
            UpdatedOn = csl.UpdatedOn;
            UpdatedBy = csl.UpdatedBy;
            TenantId = csl.TenantId;
            IsDeleted = csl.IsDeleted;
            DeletedOn = csl.DeletedOn;
            StartTime = csl.StartTime;
            EndTime = csl.EndTime;
            TeacherId = csl.TeacherId;
            SubjectId = csl.SubjectId;
            Day = csl.Day;
            ClassSessionId = csl.ClassSessionId;
            Subject = sub != null ? (sub.Name ?? string.Empty) : string.Empty;
            Teacher = emp != null ? (string.Join(" ", new[] { emp.FirstName, emp.MiddleName, emp.LastName }
                            .Where(part => !string.IsNullOrWhiteSpace(part)))) : string.Empty;
            ShiftId = csl.ShiftId;
        }

    }
}
