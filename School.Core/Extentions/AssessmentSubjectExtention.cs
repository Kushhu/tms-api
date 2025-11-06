// <copyright file="AssessmentSubjectExtention.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>01-08-2024</date>
// <summary>Create list using extention method</summary>

using School.Data.Entities;

namespace School.Core.Extentions
{
    /// <summary>
    /// Assessment Subject Link class
    /// </summary>
    public static class AssessmentSubjectExtention
    {
        /// <summary>
        /// Get assessment subject link list
        /// </summary>
        public static List<AssessmentSubjectLink> ToAssessmentSubjectLinkList(this IQueryable<AssessmentSubjectLink> query)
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
                SubjectId = asl.SubjectId,
                AssessmentId = asl.AssessmentId,
                Date = asl.Date,
                StartTime = asl.StartTime,
                EndTime = asl.EndTime,
                TotalMarks = asl.TotalMarks,
                CutoffMarks = asl.CutoffMarks,
                Status = asl.Status
            }).ToList();
        }
    }
}
