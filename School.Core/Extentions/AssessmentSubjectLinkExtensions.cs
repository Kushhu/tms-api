// <copyright file="AssessmentSubjectLinkExtensions.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>29-07-2024</date>
// <summary>Create list using extention method</summary>

using School.Data.Entities;

namespace School.Data.Results
{
    public static class AssessmentSubjectLinkExtensions
    {
        public static List<AssessmentSubjectLink> ToDtoList(this IQueryable<AssessmentSubjectLink> query)
        {
            return query.Select(asl => new AssessmentSubjectLink
            {
                Uid = asl.Uid,
                CreatedBy = asl.CreatedBy,
                CreatedOn = asl.CreatedOn,
                UpdatedOn = asl.UpdatedOn,
                UpdatedBy = asl.UpdatedBy,
                TenantId = asl.TenantId,
                IsDeleted = asl.IsDeleted,
                DeletedOn = asl.DeletedOn,
                AssessmentId = asl.AssessmentId,
                Date = asl.Date,
                StartTime = asl.StartTime,
                EndTime = asl.EndTime,
                SubjectId = asl.SubjectId,
                TotalMarks = asl.TotalMarks,
                CutoffMarks = asl.CutoffMarks,
                Status = asl.Status
            }).ToList();
        }
    }
}
