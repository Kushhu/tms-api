// <copyright file="ClassFeeResult.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>26-07-2024</date>
// <summary>Class fee result external fields</summary>

using School.Data.Entities;

namespace School.Data.Results
{
    public class ClassFeeResult: ClassFee
    {
        public List<ClassFeeStructure>? ClassFeeStructure { get; set; }
        public ClassFeeResult(ClassFee entity) {
            ClassId = entity.ClassId;
            Uid = entity.Uid;
            EducationYearId = entity.EducationYearId;
            ClassShiftLinkId = entity.ClassShiftLinkId;
            Name = entity.Name;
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
