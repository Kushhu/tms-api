// <copyright file="ClassStudentLinkResult.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>05-08-2024</date>
// <summary>Class student link result external fields</summary>

using School.Data.Entities;

namespace School.Data.Results
{
    public class ClassStudentLinkResult: ClassStudentLink
    {
        public string? StudentName { get; set; }
        public string? StudentUniqueNo { get; set; }
        public string? Phone { get; set; }
        public string? ProfileUrl { get; set; }
        public string? Email { get; set; }
        public Guid? ShiftId { get; set; }
        public Guid? SectionId { get; set; }

        public ClassStudentLinkResult(ClassStudentLink link, Student student, Guid? shiftId, Guid? sectionId)
        {
            Uid = link.Uid;
            CreatedBy = link.CreatedBy;
            CreatedOn = link.CreatedOn;
            UpdatedOn = link.UpdatedOn;
            UpdatedBy = link.UpdatedBy;
            TenantId = link.TenantId;
            IsDeleted = link.IsDeleted;
            DeletedOn = link.DeletedOn;
            ClassStudentId = link.ClassStudentId;
            StudentId = link.StudentId;
            ClassId = link.ClassId;
            ClassFee = link.ClassFee;
            FeeDiscount = link.FeeDiscount;
            FeeDuration = link.FeeDuration;
            EducationYearId = link.EducationYearId;
            ClassShiftLinkId = link.ClassShiftLinkId;
            StudentName = string.Join(" ", new[] { student.FirstName, student.MiddleName, student.LastName }
                            .Where(part => !string.IsNullOrWhiteSpace(part)));
            StudentUniqueNo = student.UniqueNo;
            Phone = student.Phone1;
            ProfileUrl = student.ProfileUrl;
            Email = student.Email;
            ShiftId = shiftId;
            SectionId = sectionId;
        }
    }
}
