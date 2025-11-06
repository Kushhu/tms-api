// <copyright file="AccountTypeSeed.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>23-10-2024</date>
// <summary>AccountTypeSeed class</summary>

using School.Data.Entities;
using School.Data.Helpers;
using School.DB.Context;

namespace School.DB.Seeds
{
    public class AccountTypeSeed : BaseSeed
    {
        public AccountTypeSeed(TenantContext context)
            : base(context)
        {

        }

        public override void Init()
        {
            IList<AccountType> accountTypes = new List<AccountType>();

            if (context.AccountType.Count() == 0)
            {
                accountTypes.Add(new AccountType()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Savings",
                    Code = "SAV",
                    Description = "An interest-earning account for regular deposits and withdrawals",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                accountTypes.Add(new AccountType()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Current",
                    Code = "CUR",
                    Description = "A non-interest account for frequent transactions, mostly for businesses",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                context.AccountType.AddRange(accountTypes);
                context.SaveChanges();
            }
        }
    }
}
