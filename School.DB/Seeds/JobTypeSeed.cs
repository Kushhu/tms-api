// <copyright file="JobTypeSeed.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Prerak</author>
// <date>23-07-2024</date>
// <summary>JobTypeSeed class </summary>

using School.Data.Entities;
using School.DB.Context;
using School.Data.Helpers;

namespace School.DB.Seeds
{
    public class JobTypeSeed :BaseSeed
    {
        public JobTypeSeed(TenantContext context)
         : base(context) { }

        public override void Init()
        {
            IList<JobType> jobtypes = new List<JobType>();

            if(context.JobType.Count()== 0)
            {
                jobtypes.Add(new JobType()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Full-Time",
                    Code = "FT",
                    Description = "Full time employee",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                jobtypes.Add(new JobType()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Part-Time",
                    Code = "PT",
                    Description = "Part Time employee",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                jobtypes.Add(new JobType()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Contract",
                    Code = "CON",
                    Description = "Contract base employee",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                context.JobType.AddRange(jobtypes);
                context.SaveChanges();
            }
        }

    }
}
