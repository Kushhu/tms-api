// <copyright file="ResignationApplication.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>28-10-2024</date>
// <summary>Represents a record of resignation application.</summary>

using School.Data.Enums;

namespace School.Data.Entities
{
    public class ResignationApplication : ActiveCreateDeleteUpdate
    {
        public Guid? UserId { get; set; }
        public DateTime Date { get; set; }
        public string? Reason { get; set; }
        public ResignationStatus ApprovalStatus { get; set; }
        public Guid? ApprovedBy { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public string? Remarks { get; set; }
        public string? RejectReason { get; set; }
        public DateTime LastWorkingDate { get; set; }

    }
}
