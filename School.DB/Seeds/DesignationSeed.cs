// <copyright file="DesignationSeed.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Prerak</author>
// <date>20-09-2024</date>
// <summary>DesignationSeed class </summary>

using School.Data.Entities;
using School.DB.Context;
using School.Data.Helpers;


namespace School.DB.Seeds
{
    public class DesignationSeed :BaseSeed
    {
        public DesignationSeed(TenantContext context)
        : base(context) { }

        public override void Init()
        {
            IList<Designation> designation = new List<Designation>();

            if (context.Designation.Count() == 0)
            {
                designation.Add(new Designation()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Principle",
                    Code = "PRI",
                    Description = "Principle of school",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                designation.Add(new Designation()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Teacher",
                    Code = "TCH",
                    Description = "Teacher of school",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                designation.Add(new Designation()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Admin",
                    Code = "ADM",
                    Description = "Admin of school",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                context.Designation.AddRange(designation);
                context.SaveChanges();
            }
        }


    }
}
