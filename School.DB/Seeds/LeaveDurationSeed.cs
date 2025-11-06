// <copyright file="LeaveDurationSeed.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>03-10-2024</date>
// <summary>Leave duration Seed class </summary>

using School.Data.Entities;
using School.Data.Helpers;
using School.DB.Context;

namespace School.DB.Seeds
{
    public class LeaveDurationSeed : BaseSeed
    {
        public LeaveDurationSeed(TenantContext context)
            : base(context)
        {

        }

        public override void Init()
        {
            IList<LeaveDuration> leaveDuration = new List<LeaveDuration>();

            if (context.LeaveDuration.Count() == 0)
            {
                leaveDuration.Add(new LeaveDuration()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Monthly",
                    Code = "MTL",
                    Description = "Monthly",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                leaveDuration.Add(new LeaveDuration()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Yearly",
                    Code = "YRL",
                    Description = "Yearly",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                context.LeaveDuration.AddRange(leaveDuration);
                context.SaveChanges();
            }
        }
    }
}
