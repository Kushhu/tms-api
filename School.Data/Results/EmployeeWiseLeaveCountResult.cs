// <copyright file="EmployeeWiseLeaveCountResult.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>20-09-2024</date>
// <summary>Class for user employee wise leave count</summary>

namespace School.Data.Results
{
    public class EmployeeWiseLeaveCountResult
    {
        public Guid LeaveTypeId { get; set; }
        public string? LeaveType { get; set; }
        public decimal TotalLeaves { get; set; }
        public decimal UsedLeave { get; set; }
        public decimal PendingToApprove { get; set; }
        public decimal AvailableLeave { get; set; }
    }
}
