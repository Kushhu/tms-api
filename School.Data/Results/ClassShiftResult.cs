// <copyright file="ClassShiftResult.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>27-07-2024</date>
// <summary>Class shift result external fields</summary>

using School.Data.Entities;

namespace School.Data.Results
{
    public class ClassShiftResult : ClassShift
    {
        public List<ClassShiftLink>? ShiftLink { get; set; }
        public ClassShiftResult(ClassShift entity)
        {
            ClassId = entity.ClassId;
            Uid = entity.Uid;
            EducationYearId = entity.EducationYearId;
            TenantId = entity.TenantId;
            IsActive = entity.IsActive;
            CreatedBy = entity.CreatedBy;
            CreatedOn = entity.CreatedOn;
            UpdatedBy = entity.UpdatedBy;
            UpdatedOn = entity.UpdatedOn;
            IsDeleted = entity.IsDeleted;
            DeletedOn = entity.DeletedOn;
        }
    }
}
