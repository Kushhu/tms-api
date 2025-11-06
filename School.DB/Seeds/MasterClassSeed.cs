// <copyright file="MasterClassSeed.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>27-06-2024</date>
// <summary>MasterClassSeed class </summary>

using School.Data.Entities;
using School.Data.Helpers;
using School.DB.Context;

namespace School.DB.Seeds
{
    public class MasterClassSeed : BaseSeed
    {
        public MasterClassSeed(TenantContext context)
            : base(context)
        {

        }

        public override void Init()
        {
            IList<MasterClass> classes = new List<MasterClass>();

            if (context.City.Count() == 0)
            {
                classes.Add(new MasterClass()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "1",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                classes.Add(new MasterClass()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "2",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                classes.Add(new MasterClass()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "3",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                classes.Add(new MasterClass()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "4",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                classes.Add(new MasterClass()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "5",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                classes.Add(new MasterClass()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "6",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                classes.Add(new MasterClass()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "7",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                classes.Add(new MasterClass()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "8",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                classes.Add(new MasterClass()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "9",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                classes.Add(new MasterClass()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "10",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                classes.Add(new MasterClass()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "11",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                classes.Add(new MasterClass()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "12",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                context.MasterClass.AddRange(classes);
                context.SaveChanges();
            }
        }
    }
}
