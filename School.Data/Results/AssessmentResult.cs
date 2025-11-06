// <copyright file="AssessmentResult.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>07-08-2024</date>
// <summary>Set ecternal fields - education name & class name</summary>

using School.Data.Entities;

namespace School.Data.Results
{
    public class AssessmentResult : Assessment
    {
        public string? Class { get; set; }
        public string? EducationYear { get; set; }
        public string? Status { get; set; }
        public List<AssessmentSubjectLink>? Subjects { get; set; }

        public AssessmentResult(Assessment item, Class? c, EducationYear? e)
        {
            Name = item.Name;
            ClassId = item.ClassId;
            StartDate = item.StartDate;
            EndDate = item.EndDate;
            Class = c == null ? string.Empty : c.Name;
            EducationYear = e == null ? string.Empty : e.Name;
            ClassShiftLinkId = item.ClassShiftLinkId;
            IsActive = item.IsActive;
            TenantId = item.TenantId;
            Uid = item.Uid;
            CreatedBy = item.CreatedBy;
            CreatedOn = item.CreatedOn;
            UpdatedBy = item.UpdatedBy;
            UpdatedOn = item.UpdatedOn;
            IsDeleted = item.IsDeleted;
            DeletedOn = item.DeletedOn;
            EducationYearId = item.EducationYearId;
            ExamTypeId = item.ExamTypeId;
        }
     
        }
}
