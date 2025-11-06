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
    public class PayConfigSeed : BaseSeed
    {
        private Guid TenantId;
        
        public PayConfigSeed(TenantContext context)
            : base(context)
        {
        }

        public void SetTenant(Guid tenantId)
        {
            this.TenantId = tenantId;
        }

        public override void Init()
        {
            IList<PayConfig> configs = new List<PayConfig>();

            configs.Add(new PayConfig()
            {
                Uid = new Guid(Guid.NewGuid().ToString()),
                Key = "WorkDays",
                Code = "WRKDY",
                Value = "",
                TenantId = this.TenantId,
                CreatedOn = Utility.GetCurrentDateTime(),
                IsDeleted = false,
                IsActive = true,
            });
            configs.Add(new PayConfig()
            {
                Uid = new Guid(Guid.NewGuid().ToString()),
                Key = "Pay Date",
                Code = "PAYDT",
                Value = "",
                TenantId = this.TenantId,
                CreatedOn = Utility.GetCurrentDateTime(),
                IsDeleted = false,
                IsActive = true,
            });

            context.PayConfig.AddRange(configs);
            context.SaveChanges();
        }
    }
}
