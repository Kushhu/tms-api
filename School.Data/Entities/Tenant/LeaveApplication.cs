// <copyright file="LeaveType.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>02-09-2024</date>
// <summary>Represents a LeaveType class.</summary>

using System.ComponentModel.DataAnnotations;

namespace School.Data.Entities
{
    public class LeaveApplication : ActiveCreateDeleteUpdate
    {
        public Guid? EmployeeId { get; set; }
        public Guid UserId { get; set; }
        public Guid LeaveTypeId { get; set; }

        [Required, StringLength(500), Length(5, 500)]
        public string? Reason { get; set; }

        [Required]
        public DateTime StartDate { get; set; }
        
        [Required]
        public DateTime EndDate { get; set; }

        public int Days { get; set; }

        public Guid StatusId { get; set; }
        public string? CancelReason { get; set; }
        public Guid? CanceledBy { get; set; }

        public DateTime? AppliedOn { get; set; }

    }
}
