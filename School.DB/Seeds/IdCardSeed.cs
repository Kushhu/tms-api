// <copyright file="IdCardSeed.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Hiren</author>
// <date>06-03-2025</date>
// <summary>Id Card Seed </summary>

using School.Data.Entities;
using School.Data.Helpers;
using School.DB.Context;

namespace School.DB.Seeds
{
    public class IdCardSeed : BaseSeed
    {
        public IdCardSeed(TenantContext context)
           : base(context)
        {

        }

        public override void Init()
        {
            IList<IdCardTemplate> idCardTemplates = new List<IdCardTemplate>();

            if (context.IdCardTemplate.Count() == 0)
            {
                idCardTemplates.Add(new IdCardTemplate()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Student Id Card 1",
                    Value = "StudentIdCard1.html",
                    UserCode = "STD",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                idCardTemplates.Add(new IdCardTemplate()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Employee Id Card 1",
                    Value = "EmployeeTemplate1.html",
                    UserCode = "EMP",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                idCardTemplates.Add(new IdCardTemplate()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Visitor Id Card 1",
                    Value = "VisitorTemplate1.html",
                    UserCode = "VIS",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                context.IdCardTemplate.AddRange(idCardTemplates);
                context.SaveChanges();
            }
        }
    }
}
