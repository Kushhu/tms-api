// <copyright file="ClassSessionLinkExtention.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>30-07-2024</date>
// <summary>Create list using extention method</summary>

using School.Data.Entities;

namespace School.Core.Extentions
{
    /// <summary>
    /// Class Session Link class
    /// </summary>
    public static class ClassSessionLinkExtention
    {
        /// <summary>
        /// Get class session link list
        /// </summary>
        public static List<ClassSessionDayLink> ToClassSessionLinkList(this IEnumerable<ClassSessionDayLink> query)
        {
            return query.Select(csl => new ClassSessionDayLink
            {
                Uid = csl.Uid,
                CreatedBy = csl.CreatedBy,
                CreatedOn = csl.CreatedOn,
                UpdatedOn = csl.UpdatedOn,
                UpdatedBy = csl.UpdatedBy,
                TenantId = csl.TenantId,
                IsDeleted = csl.IsDeleted,
                DeletedOn = csl.DeletedOn,
                StartTime = csl.StartTime,
                EndTime = csl.EndTime,
                TeacherId = csl.TeacherId,
                SubjectId = csl.SubjectId,
                Day = csl.Day,
                ClassSessionId = csl.ClassSessionId
            }).ToList();
        }
    }
}
