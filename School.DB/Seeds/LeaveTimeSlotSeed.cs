// <copyright file="CitySeed.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>17-09-2024</date>
// <summary>Leave time slots Seed class </summary>

using School.Data.Entities;
using School.Data.Helpers;
using School.DB.Context;

namespace School.DB.Seeds
{
    public class LeaveTimeSlotSeed : BaseSeed
    {
        public LeaveTimeSlotSeed(TenantContext context)
            : base(context)
        {

        }

        public override void Init()
        {
            IList<LeaveTimeSlot> timeSlots = new List<LeaveTimeSlot>();

            if (context.LeaveTimeSlot.Count() == 0)
            {
                timeSlots.Add(new LeaveTimeSlot()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "First Half",
                    Code = "FIRST",
                    Description = "Leave for first half",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                timeSlots.Add(new LeaveTimeSlot()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Second Half",
                    Code = "SCNDH",
                    Description = "Leave for second half",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                timeSlots.Add(new LeaveTimeSlot()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Full Day",
                    Code = "FULLD",
                    Description = "Leave for full day",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                context.LeaveTimeSlot.AddRange(timeSlots);
                context.SaveChanges();
            }
        }
    }
}
