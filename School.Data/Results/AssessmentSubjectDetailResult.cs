// <copyright file="AssessmentResult.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>07-08-2024</date>
// <summary>Set ecternal fields - education name & class name</summary>

using School.Data.Entities;

namespace School.Data.Results
{
    public class AssessmentSubjectDetailResult : AssessmentSubjectLink
    {
        public string? SubjectName { get; set; }
        public AssessmentSubjectDetailResult(AssessmentSubjectLink examSubject, Subject subject)
        {
            Date = examSubject.Date;
            StartTime = examSubject.StartTime;
            EndTime = examSubject.EndTime;
            SubjectId = examSubject.SubjectId;
            AssessmentId = examSubject.AssessmentId;
            SubjectName = subject.Name;
            TotalMarks = examSubject.TotalMarks;
            CutoffMarks = examSubject.CutoffMarks;
            Status = examSubject.Status;
            IsActive = examSubject.IsActive;
            TenantId = examSubject.TenantId;
            Uid = examSubject.Uid;
            CreatedBy = examSubject.CreatedBy;
            CreatedOn = examSubject.CreatedOn;
            UpdatedBy = examSubject.UpdatedBy;
            UpdatedOn = examSubject.UpdatedOn;
            IsDeleted = examSubject.IsDeleted;
            DeletedOn = examSubject.DeletedOn;
        }
    }
}
