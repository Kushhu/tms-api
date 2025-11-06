// <copyright file="FeeTypeSeed.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>27-06-2024</date>
// <summary>FeeTypeSeed class </summary>

using School.Data.Entities;
using School.Data.Helpers;
using School.DB.Context;

namespace School.DB.Seeds
{
    public class FeeTypeSeed : BaseSeed
    {
        public FeeTypeSeed(TenantContext context)
            : base(context)
        {

        }

        public override void Init()
        {
            IList<FeeType> feeTypes = new List<FeeType>();

            if (context.FeeMode.Count() == 0)
            {
                feeTypes.Add(new FeeType()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Regular",
                    Code = "RGL",
                    Description = "Regular Payment.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                feeTypes.Add(new FeeType()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Donation",
                    Code = "DNN",
                    Description = "Donation Payment.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                feeTypes.Add(new FeeType()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Cultural",
                    Code = "CLL",
                    Description = "Donation Payment.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                context.FeeType.AddRange(feeTypes);
                context.SaveChanges();
            }
        }
    }
}
