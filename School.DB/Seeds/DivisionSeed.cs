// <copyright file="DivisionSeed.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>02-09-2024</date>
// <summary>DivisionSeed class </summary>

using School.Data.Entities;
using School.Data.Helpers;
using School.DB.Context;

namespace School.DB.Seeds
{
    public class DivisionSeed : BaseSeed
    {
        public DivisionSeed(TenantContext context)
           : base(context)
        {

        }

        public override void Init()
        {
            IList<Division> divisions = new List<Division>();

            if (context.Medium.Count() == 0)
            {
                divisions.Add(new Division()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Primary",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                divisions.Add(new Division()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Secondary",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                context.Division.AddRange(divisions);
                context.SaveChanges();
            }
        }
    }
}
