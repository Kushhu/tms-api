// <copyright file="LeaveStatusSeed.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>03-10-2024</date>
// <summary>Leave status Seed class </summary>

using School.Data.Entities;
using School.Data.Helpers;
using School.DB.Context;

namespace School.DB.Seeds
{
    public class LeaveStatusSeed : BaseSeed
    {
        public LeaveStatusSeed(TenantContext context)
            : base(context)
        {

        }

        public override void Init()
        {
            IList<LeaveStatus> leaveStatus = new List<LeaveStatus>();

            if (context.LeaveStatus.Count() == 0)
            {
                leaveStatus.Add(new LeaveStatus()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Approved",
                    Code = "APR",
                    Description = "Approved leave status",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                leaveStatus.Add(new LeaveStatus()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Pending",
                    Code = "PND",
                    Description = "Pending leave status",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                leaveStatus.Add(new LeaveStatus()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Cancel",
                    Code = "CNC",
                    Description = "Cancel leave status",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                leaveStatus.Add(new LeaveStatus()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Rejected",
                    Code = "RJT",
                    Description = "Reject leave status",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                context.LeaveStatus.AddRange(leaveStatus);
                context.SaveChanges();
            }
        }
    }
}
