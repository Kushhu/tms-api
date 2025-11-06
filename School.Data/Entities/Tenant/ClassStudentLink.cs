// <copyright file="ClassStudentLink.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>10-06-2024</date>
// <summary>Represents a class link record of student.</summary>

namespace School.Data.Entities
{
    public class ClassStudentLink : ActiveCreateDeleteUpdate
    {
        public Guid StudentId { get; set; }
        public Guid ClassId { get; set; }
        public decimal ClassFee { get; set; }
        public decimal FeeDiscount { get; set; }
        public string? FeeDuration { get; set; }
        public Guid EducationYearId { get; set; }
        public Guid ClassStudentId { get; set; }
        public Guid ClassShiftLinkId { get; set; }

        public ClassStudentLink Clone()
        {
            return new ClassStudentLink
            {
                Uid = this.Uid,
                CreatedBy = this.CreatedBy,
                CreatedOn = this.CreatedOn,
                UpdatedOn = this.UpdatedOn,
                UpdatedBy = this.UpdatedBy,
                IsDeleted = this.IsDeleted,
                DeletedOn = this.DeletedOn,
                IsActive = this.IsActive,
                TenantId = this.TenantId,
                StudentId = this.StudentId,
                ClassId = this.ClassId,
                ClassFee = this.ClassFee,
                FeeDiscount = this.FeeDiscount,
                FeeDuration = this.FeeDuration,
                EducationYearId = this.EducationYearId,
                ClassStudentId = this.ClassStudentId,
                ClassShiftLinkId = this.ClassShiftLinkId
            };
        }
    }
}
