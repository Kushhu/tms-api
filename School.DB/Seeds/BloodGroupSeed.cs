// <copyright file="BloodGroupSeed.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>27-06-2024</date>
// <summary>BloodGroupSeed class </summary>

using School.Data.Entities;
using School.Data.Helpers;
using School.DB.Context;

namespace School.DB.Seeds
{
    public class BloodGroupSeed : BaseSeed
    {
        public BloodGroupSeed(TenantContext context)
            : base(context)
        {

        }

        public override void Init()
        {
            IList<BloodGroup> bloodGroups = new List<BloodGroup>();

            if (context.State.Count() == 0)
            {
                bloodGroups.Add(new BloodGroup()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "A+",
                    Code = "AP",
                    Description = "Can donate to A+ and AB+; can receive from A+, A-, O+, O-.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                bloodGroups.Add(new BloodGroup()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "A-",
                    Code = "AN",
                    Description = "Can donate to A+, A-, AB+, AB-; can receive from A- and O-.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                bloodGroups.Add(new BloodGroup()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "B+",
                    Code = "BP",
                    Description = "Can donate to B+ and AB+; can receive from B+, B-, O+, O-.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                bloodGroups.Add(new BloodGroup()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "B-",
                    Code = "BN",
                    Description = "Can donate to B+, B-, AB+, AB-; can receive from B- and O-.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                bloodGroups.Add(new BloodGroup()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "AB+",
                    Code = "ABP",
                    Description = "Universal recipient; can receive from all blood types; can donate to AB+ only.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                bloodGroups.Add(new BloodGroup()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "AB-",
                    Code = "ABN",
                    Description = "Can donate to AB+ and AB-; can receive from AB-, A-, B-, O-.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                bloodGroups.Add(new BloodGroup()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "O+",
                    Code = "OP",
                    Description = "Universal donor for red blood cells; can donate to any positive blood type (A+, B+, AB+, O+).",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                bloodGroups.Add(new BloodGroup()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "O-",
                    Code = "ON",
                    Description = "Universal donor for all blood types; can donate to anyone.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                context.BloodGroup.AddRange(bloodGroups);
                context.SaveChanges();
            }
        }
    }
}
