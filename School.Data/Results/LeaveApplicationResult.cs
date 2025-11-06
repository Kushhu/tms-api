// <copyright file="LeaveApplicationResult.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>02-09-2024</date>
// <summary>Leave application result external fields</summary>

using School.Data.Entities;

namespace School.Data.Results
{
    public class LeaveApplicationResult : LeaveApplication
    {
        public string? LeaveType { get; set; }
        public string? LeaveStatus { get; set; }
        public string? StatusCode { get; set; }
        public List<LeaveApplicationLink>? LeaveApplicationLink { get; set; }
        public LeaveApplicationResult(LeaveApplication entity, LeaveType? type, LeaveStatus? status)
        {
            EmployeeId = entity.EmployeeId;
            LeaveTypeId = entity.LeaveTypeId;
            LeaveType = type == null ? string.Empty : type!.Name!;
            Reason = entity.Reason;
            StartDate = entity.StartDate;
            EndDate = entity.EndDate;
            Days = entity.Days;
            StatusId = entity.StatusId;
            CancelReason = entity.CancelReason;
            CanceledBy = entity.CanceledBy;
            Uid = entity.Uid;
            TenantId = entity.TenantId;
            CreatedBy = entity.CreatedBy;
            CreatedOn = entity.CreatedOn;
            UpdatedBy = entity.UpdatedBy;
            UpdatedOn = entity.UpdatedOn;
            IsDeleted = entity.IsDeleted;
            DeletedOn = entity.DeletedOn;
            IsActive = entity.IsActive;
            UserId = entity.UserId;
            AppliedOn = entity.AppliedOn;
            LeaveStatus = status == null ? string.Empty : status.Name ?? string.Empty;
            StatusCode = status == null ? string.Empty : status.Code ?? string.Empty;
        }
    }
}
