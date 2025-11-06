// <copyright file="ClassFeeLinkExtention.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>29-07-2024</date>
// <summary>Create list using extention method</summary>

using School.Data.Entities;

namespace School.Core.Extentions
{
    /// <summary>
    /// Class Shift Link class
    /// </summary>
    public static class ClassFeeLinkExtention
    {
        /// <summary>
        /// Get class shift link list
        /// </summary>
        public static List<ClassShiftLink> ToClassShiftLinkList(this IQueryable<ClassShiftLink> query)
        {
            return query.Select(cfs => new ClassShiftLink
            {
                Uid = cfs.Uid,
                CreatedBy = cfs.CreatedBy,
                CreatedOn = cfs.CreatedOn,
                UpdatedOn = cfs.UpdatedOn,
                UpdatedBy = cfs.UpdatedBy,
                TenantId = cfs.TenantId,
                IsDeleted = cfs.IsDeleted,
                DeletedOn = cfs.DeletedOn,
                ShiftId = cfs.ShiftId,
                SectionId = cfs.SectionId,
                TeacherId = cfs.TeacherId,
                ClassShiftId = cfs.ClassShiftId
            }).ToList();
        }
    }
}
