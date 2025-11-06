// <copyright file="StudentFeeService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Ruchit</author>
// <date>13-06-2024</date>
// <summary>Student fee external fields</summary>

using School.Data.Entities;

namespace School.Data.Results
{
    public class StudentFeeResult : StudentFee
    {
        public string? Student { get; set; }
        public string? Class { get; set; }
        public string? FeeModeName { get; set; }
        public string? FeeTypeName { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }



        public StudentFeeResult(StudentFee item, Student s, Class c, FeeMode m, FeeType t) {
            Amount = item.Amount;
            ClassId = item.ClassId;
            ClassShiftLinkId = item.ClassShiftLinkId;
            Comment = item.Comment;
            FeeDate = item.FeeDate;
            FeeModeCode = item.FeeModeCode;
            FeeTypeCode = item.FeeTypeCode;
            PaymentId = item.PaymentId;
            TransactionId = item.TransactionId;
            ReceiverName = item.ReceiverName;
            StudentId = item.StudentId;
            Student = ((s.FirstName ?? string.Empty) + " " + (s.LastName ?? string.Empty)).Trim();
            Class = c.Name ?? string.Empty;
            FeeModeName = m.Name ?? string.Empty;
            FeeTypeName = t.Name ?? string.Empty;
            Uid = item.Uid;
            TenantId = item.TenantId;
            CreatedBy = item.CreatedBy;
            CreatedOn = item.CreatedOn;
            UpdatedBy = item.UpdatedBy;
            UpdatedOn = item.UpdatedOn;
            IsActive = item.IsActive;
            EducationYearId = item.EducationYearId;
            Name = s.FirstName;
            Email= s.Email;
            Phone = s.Phone1;
        }
    }
}
