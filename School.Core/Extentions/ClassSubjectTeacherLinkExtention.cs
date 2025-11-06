// <copyright file="ClassSubjectTeacherLinkExtention.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>29-07-2024</date>
// <summary>Create list using extention method</summary>

using School.Data.Entities;

namespace School.Core.Extentions
{
    /// <summary>
    /// Class Subject Teacher Link class
    /// </summary>
    public static class ClassSubjectTeacherLinkExtention
    {
        /// <summary>
        /// Get class subject teacher link list
        /// </summary>
        public static List<ClassSubjectTeacherLink> ToClassSubjectTeacherLinkList(this IQueryable<ClassSubjectTeacherLink> query)
        {
            return query.Select(cst => new ClassSubjectTeacherLink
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
                TeacherId = cst.TeacherId,
                ClassSubjectId = cst.ClassSubjectId,
            }).ToList();
        }
    }
}
