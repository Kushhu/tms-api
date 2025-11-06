// <copyright file="ClassStudentResult.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>30-07-2024</date>
// <summary>Class student result external fields</summary>

using School.Data.Entities;

namespace School.Data.Results
{
    public class ClassStudentResult : ClassStudent
    {
        public List<ClassStudentLinkResult>? Students { get; set; }
        public ClassStudentResult(ClassStudent entity)
        {
            Uid = entity.Uid;
            CreatedBy = entity.CreatedBy;
            CreatedOn = entity.CreatedOn;
            UpdatedOn = entity.UpdatedOn;
            UpdatedBy = entity.UpdatedBy;
            TenantId = entity.TenantId;
            IsDeleted = entity.IsDeleted;
            DeletedOn = entity.DeletedOn;
            ClassId = entity.ClassId;
            EducationYearId = entity.EducationYearId;
            ClassShiftLinkId = entity.ClassShiftLinkId;
        }

    }
}
