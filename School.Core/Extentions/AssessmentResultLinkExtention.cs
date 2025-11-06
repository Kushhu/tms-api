// <copyright file="AssessmentResultLinkExtention.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>09-08-2024</date>
// <summary>Create list using extention method</summary>

using School.Data.Entities;

namespace School.Core.Extentions
{
    /// <summary>
    /// Assessment Result Link class
    /// </summary>
    public static class AssessmentResultLinkExtention
    {
        /// <summary>
        /// Get class Assessment Result link list
        /// </summary>
        public static List<AssessmentResultLink> ToAssessmentResultLinkList(this IQueryable<AssessmentResultLink> query)
        {
            return query.Select(cst => new AssessmentResultLink
            {
                Uid = cst.Uid,
                CreatedBy = cst.CreatedBy,
                CreatedOn = cst.CreatedOn,
                UpdatedOn = cst.UpdatedOn,
                UpdatedBy = cst.UpdatedBy,
                TenantId = cst.TenantId,
                IsDeleted = cst.IsDeleted,
                DeletedOn = cst.DeletedOn,
                SubjectId = cst.SubjectId,
                AssessmentId = cst.AssessmentId,
                AssessmentSubjectLinkId = cst.AssessmentSubjectLinkId,
                ClassId = cst.ClassId,
                StudentId = cst.StudentId,
                Attendance = cst.Attendance,
                ObtainMarks = cst.ObtainMarks
            }).ToList();
        }
    }
}
