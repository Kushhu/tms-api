// <copyright file="ClassFeeReportReult.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>16-12-2024</date>
// <summary>Class fee report external fields</summary>

using School.Data.Entities;

namespace School.Data.Results
{
    /// <summary>
    /// Represents a detailed class fee report result including external fields.
    /// </summary>
    public class ClassFeeReportReult : StudentFee
    {
        public string? Student { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Class { get; set; }
        public string? FeeModeName { get; set; }
        public string? FeeTypeName { get; set; }
        public string? Shift { get; set; }
        public string? Section { get; set; }
        public decimal TotalFees { get; set; }
        public decimal PaidFees { get; set; }
        public string? ProfileUrl { get; set; }
        public ClassFeeReportReult(StudentFee item, Student student, 
            Class classEntity, FeeMode feeMode, FeeType feeType, 
            Shift shift, Section section, decimal total, decimal paidFee)
        {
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
            Uid = item.Uid;
            TenantId = item.TenantId;
            CreatedBy = item.CreatedBy;
            CreatedOn = item.CreatedOn;
            UpdatedBy = item.UpdatedBy;
            UpdatedOn = item.UpdatedOn;
            IsActive = item.IsActive;
            EducationYearId = item.EducationYearId;
            Student = string.IsNullOrWhiteSpace(student.FirstName) && string.IsNullOrWhiteSpace(student.LastName)
                ? string.Empty
                : $"{student.FirstName} {student.LastName}".Trim();
            ProfileUrl = student.ProfileUrl;
            Phone = student.Phone1;
            Email = student.Email;
            Class = classEntity.Name ?? string.Empty;
            FeeModeName = feeMode.Name ?? string.Empty;
            FeeTypeName = feeType.Name ?? string.Empty;
            Shift = shift != null ? (shift.Name ?? string.Empty) : string.Empty; 
            Section = section.Name ?? string.Empty;
            TotalFees = total;
            PaidFees = paidFee;
        }
    }
}
