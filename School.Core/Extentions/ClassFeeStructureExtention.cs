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
    /// Class Fee Link class
    /// </summary>
    public static class ClassFeeStructureExtention
    {
        /// <summary>
        /// Get class fee link list
        /// </summary>
        public static List<ClassFeeStructure> ToClassFeeStructureList(this IQueryable<ClassFeeStructure> query)
        {
            return query.Select(cfs => new ClassFeeStructure
            {
                Uid = cfs.Uid,
                CreatedBy = cfs.CreatedBy,
                CreatedOn = cfs.CreatedOn,
                UpdatedOn = cfs.UpdatedOn,
                UpdatedBy = cfs.UpdatedBy,
                TenantId = cfs.TenantId,
                IsDeleted = cfs.IsDeleted,
                DeletedOn = cfs.DeletedOn,
                ClassId = cfs.ClassId,
                FeeComponentId = cfs.FeeComponentId,
                Amount = cfs.Amount,
                ClassFeeId = cfs.ClassFeeId,
            }).ToList();
        }
    }
}
