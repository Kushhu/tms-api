// <copyright file="RoleSeed.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Ruchit</author>
// <date>20-06-2024</date>
// <summary>RoleSeed interface </summary>

using School.Data.Entities;
using School.Data.Enums;
using School.Data.Helpers;
using School.DB.Context;

namespace School.DB.Seeds
{
    public class SchoolSeed : BaseSeed
    {
        public SchoolSeed(TenantContext context)
            : base(context)
        {

        }

        public override void Init()
        {
            IList<Data.Entities.School> schools = [];
            IList<User> users = [];

            if (context.School.Count() == 0)
            {
                Guid tenantId = new Guid(Guid.NewGuid().ToString());
                Guid schoolId = new Guid(Guid.NewGuid().ToString());

                context.School.Add(new Data.Entities.School()
                {
                    Uid = schoolId,
                    TenantId = tenantId,
                    Name = "School",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                context.School.AddRange(schools);

                users.Add(new User()
                {
                    SchoolId = schoolId,
                    TenantId = tenantId,
                    UserName = "kwiqwork",
                    Name = "Master Admin",
                    Email = "info@kwiqwork.com",
                    Role = nameof(Roles.Kwiq),
                    Password = Utility.GetHash("KW.School@123"),
                    Phone = "9638109585",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                context.User.AddRange(users);
                context.SaveChanges();
            }

            if (context.School.Count() == 1)
            {
                Guid tenantId = new Guid(Guid.NewGuid().ToString());
                Guid schoolId = new Guid(Guid.NewGuid().ToString());

                context.School.Add(new Data.Entities.School()
                {
                    Uid = schoolId,
                    TenantId = tenantId,
                    Name = "Chanakya Vidhya Sankul",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                context.School.AddRange(schools);

                users.Add(new User()
                {
                    SchoolId = schoolId,
                    TenantId = tenantId,
                    UserName = "chanakya",
                    Name = "Kamal Prajapati",
                    Email = "chanakyavidhyasankul@gmail.com",
                    Role = nameof(Roles.Kwiq),
                    Password = Utility.GetHash("Chanakya.School@123"),
                    Phone = "9662345612",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                context.User.AddRange(users);
                context.SaveChanges();
            }
        }
    }
}