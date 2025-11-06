// <copyright file="MediumSeed.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>02-09-2024</date>
// <summary>MediumSeed class </summary>

using School.Data.Entities;
using School.Data.Helpers;
using School.DB.Context;

namespace School.DB.Seeds
{
    public class MediumSeed : BaseSeed
    {
        public MediumSeed(TenantContext context)
           : base(context)
        {

        }

        public override void Init()
        {
            IList<Medium> medium = new List<Medium>();

            if (context.Medium.Count() == 0)
            {
                medium.Add(new Medium()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "English",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                medium.Add(new Medium()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Hindi",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                medium.Add(new Medium()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Gujarati",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                context.Medium.AddRange(medium);
                context.SaveChanges();
            }
        }
    }
}
