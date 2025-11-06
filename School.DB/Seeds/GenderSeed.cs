// <copyright file="GenderSeed.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>04-07-2024</date>
// <summary>GenderSeed class </summary>

using School.Data.Entities;
using School.Data.Helpers;
using School.DB.Context;

namespace School.DB.Seeds
{
    public class GenderSeed : BaseSeed
    {
        public GenderSeed(TenantContext context)
            : base(context)
        {

        }

        public override void Init()
        {
            IList<Gender> gender = new List<Gender>();

            if (context.Gender.Count() == 0)
            {
                gender.Add(new Gender()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Male",
                    Code = "MLE",
                    Description = "This Is Male Gender Option.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                gender.Add(new Gender()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Female",
                    Code = "FML",
                    Description = "This Is Female Gender Option.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                gender.Add(new Gender()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Other",
                    Code = "OTR",
                    Description = "This Is Other Gender Option.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                context.Gender.AddRange(gender);
                context.SaveChanges();
            }
        }
    }
}
