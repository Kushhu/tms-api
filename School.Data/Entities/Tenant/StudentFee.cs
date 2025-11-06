// <copyright file="StudentFee.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>10-06-2024</date>
// <summary>Represents a record of student fees.</summary>

namespace School.Data.Entities
{
    public class StudentFee : ActiveCreateDeleteUpdate
    {
        public Guid StudentId { get; set; }

        public Guid ClassId { get; set; }

        public Guid EducationYearId { get; set; }

        public Guid ClassShiftLinkId { get; set; }

        public DateTime FeeDate { get; set; }

        public string? FeeModeCode { get; set; }

        public decimal Amount { get; set; }

        public string? ReceiverName { get; set; }

        public string? FeeTypeCode { get; set; }

        public string? Comment { get; set; }

        public string? TransactionId { get; set; }

        public string? PaymentId { get; set; }
    }
}
