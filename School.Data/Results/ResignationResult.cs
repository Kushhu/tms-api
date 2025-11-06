// <copyright file="LeaveApplicationResult.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>14-11-2024</date>
// <summary>Resignation application result external fields</summary>

using School.Data.Entities;

namespace School.Data.Results
{
    public class ResignationResult : ResignationApplication
    {
        public string? Name { get; set; }
        public ResignationResult(ResignationApplication entity, User? user)
        {
            Name = user != null ? user.Name! : null;
            UserId = entity.UserId;
            Date = entity.Date;
            Reason = entity.Reason;
            ApprovalDate = entity.ApprovalDate;
            ApprovalStatus = entity.ApprovalStatus;
            ApprovedBy = entity.ApprovedBy;
            Remarks = entity.Remarks;
            RejectReason = entity.RejectReason;
            LastWorkingDate = entity.LastWorkingDate;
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
        }
    }
}
