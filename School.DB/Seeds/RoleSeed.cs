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
    public class RoleSeed : BaseSeed
    {
        public RoleSeed(TenantContext context)
            :base(context)
        {
            
        }

        public override void Init()
        {
            IList<Role> roles = new List<Role>();

            if (context.Role.Count() == 0)
            {
                roles.Add(new Role()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    RoleName = Roles.Kwiq.ToString(),
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                roles.Add(new Role()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    RoleName = Roles.Admin.ToString(),
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                roles.Add(new Role()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    RoleName = Roles.Principal.ToString(),
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                roles.Add(new Role()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    RoleName = Roles.Teacher.ToString(),
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                roles.Add(new Role()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    RoleName = Roles.Librarian.ToString(),
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                roles.Add(new Role()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    RoleName = Roles.Secretary.ToString(),
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                roles.Add(new Role()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    RoleName = Roles.Student.ToString(),
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                context.Role.AddRange(roles);
                context.SaveChanges();
            }
        }
    }
}