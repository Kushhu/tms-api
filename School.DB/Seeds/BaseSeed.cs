// <copyright file="TenantContext.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Ruchit</author>
// <date>20-06-2024</date>
// <summary>BaseSeed class </summary>

using School.DB.Context;

namespace School.DB.Seeds
{
    public abstract class BaseSeed : ISeeds
    {
        protected TenantContext context;

        protected BaseSeed(TenantContext tenantContext)
        {
            context = tenantContext;
        }

        public abstract void Init();
    }
}
