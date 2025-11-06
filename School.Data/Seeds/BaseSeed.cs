// <copyright file="BaseSeed.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Ruchit</author>
// <date>20-06-2024</date>
// <summary>BaseSeed class </summary>

namespace School.Data.Seeds
{
    public abstract class BaseSeed : ISeeds
    {
        //protected TenantContext
        protected BaseSeed()
        {
            
        }
        public abstract Task Init();
    }
}
