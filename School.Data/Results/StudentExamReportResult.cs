// <copyright file="StudentExamReportResult.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>16-12-2024</date>
// <summary>Student exam report external fields</summary>

using School.Data.Constants;
using School.Data.Entities;

namespace School.Data.Results
{
    public class StudentExamReportResult : Assessment
    {
        public string? Class { get; set; }
        public string? Section { get; set; }
        public decimal? ObtainMarks { get; set; }
        public decimal TotalMarks { get; set; }
        public decimal CutoffMarks { get; set; }
        public string Subject { get; set; }
        public DateTime ExamDate { get; set; }
        public string? ExamStatus { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public string? ResultStatus { get; set; }


        public StudentExamReportResult(Assessment item, AssessmentResultLink? result, Class classes, AssessmentSubjectLink subject, Section section, Subject sub)
        {
            ClassId = item.ClassId;
            ClassShiftLinkId = item.ClassShiftLinkId;
            Uid = item.Uid;
            TenantId = item.TenantId;
            CreatedBy = item.CreatedBy;
            CreatedOn = item.CreatedOn;
            UpdatedBy = item.UpdatedBy;
            UpdatedOn = item.UpdatedOn;
            IsActive = item.IsActive;
            EducationYearId = item.EducationYearId;
            Name = item.Name;
            StartDate = item.StartDate;
            EndDate = item.EndDate;
            Class = classes.Name;
            Section = section.Name;
            ObtainMarks = result!.ObtainMarks;
            TotalMarks = subject.TotalMarks;
            CutoffMarks = subject.CutoffMarks;
            Subject = sub.Name ?? string.Empty;
            ExamDate = subject.Date;
            StartTime = subject.StartTime;
            EndTime = subject.EndTime;
            ExamStatus = GetExamStatus(subject.Date, subject.StartTime, subject.EndTime);
            ResultStatus = GetExamResultStatus(subject.CutoffMarks, (result!.ObtainMarks ?? 0));
        }
        private string GetExamStatus(DateTime examDate, DateTime? startTime, DateTime? endTime)
        {
            DateTime currentDateTime = DateTime.UtcNow;

            DateTime examStart = examDate.Date.Add(startTime.Value.TimeOfDay);
            DateTime examEnd = examDate.Date.Add(endTime.Value.TimeOfDay);

            if (currentDateTime < examStart)
            {
                return StudentExamStatus.Upcoming;
            }
            else if (currentDateTime >= examStart && currentDateTime <= examEnd)
            {
                return StudentExamStatus.Ongoing;
            }
            else
            {
                return StudentExamStatus.Completed;
            }
        }

        private string GetExamResultStatus(decimal cutOffMarks, decimal obtainMarks)
        {
            if (obtainMarks >= cutOffMarks)
            {
                return StudentExamResult.Pass;
            }
            return StudentExamResult.Fail;
        }
    }
}
