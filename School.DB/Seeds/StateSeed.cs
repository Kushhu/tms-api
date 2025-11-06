// <copyright file="StateSeed.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>27-06-2024</date>
// <summary>StateSeed class </summary>

using School.Data.Entities;
using School.Data.Helpers;
using School.DB.Context;

namespace School.DB.Seeds
{
    public class StateSeed : BaseSeed
    {
        public StateSeed(TenantContext context)
            : base(context)
        {

        }

        public override void Init()
        {
            IList<State> states = new List<State>();

            if (context.State.Count() == 0)
            {
                states.Add(new State()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Andhra Pradesh",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                states.Add(new State()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Arunachal Pradesh",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                states.Add(new State()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Assam",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                states.Add(new State()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Bihar",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                states.Add(new State()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Chhattisgarh",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                states.Add(new State()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Goa",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                states.Add(new State()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Gujarat",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                states.Add(new State()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Haryana",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                states.Add(new State()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Himachal Pradesh",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                states.Add(new State()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Jharkhand",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                states.Add(new State()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Madhya Pradesh",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                states.Add(new State()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Maharashtra",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                states.Add(new State()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Manipur",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                states.Add(new State()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Meghalaya",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                states.Add(new State()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Mizoram",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                states.Add(new State()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Nagaland",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                states.Add(new State()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Odisha",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                states.Add(new State()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Punjab",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                states.Add(new State()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Rajasthan",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                states.Add(new State()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Sikkim",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                states.Add(new State()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Tamil Nadu",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                states.Add(new State()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Telangana",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                states.Add(new State()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Tripura",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                states.Add(new State()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Uttar Pradesh",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                states.Add(new State()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Uttarakhand",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                states.Add(new State()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "West Bengal",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                context.State.AddRange(states);
                context.SaveChanges();
            }
        }
    }
}
