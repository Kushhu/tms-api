// <copyright file="FeeModeSeed.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>27-06-2024</date>
// <summary>FeeModeSeed class </summary>

using School.Data.Entities;
using School.Data.Helpers;
using School.DB.Context;

namespace School.DB.Seeds
{
    public class FeeModeSeed : BaseSeed
    {
        public FeeModeSeed(TenantContext context)
            : base(context)
        {

        }

        public override void Init()
        {
            IList<FeeMode> feeModes = new List<FeeMode>();

            if (context.FeeMode.Count() == 0)
            {
                feeModes.Add(new FeeMode()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Online",
                    Code = "OLN",
                    Description = "Payment mode online.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                feeModes.Add(new FeeMode()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Cash",
                    Code = "CSH",
                    Description = "Payment mode cash.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                feeModes.Add(new FeeMode()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Cheque",
                    Code = "CQE",
                    Description = "Payment mode cheque.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                context.FeeMode.AddRange(feeModes);
                context.SaveChanges();
            }
        }
    }
}
