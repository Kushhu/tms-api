// <copyright file="CitySeed.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>27-06-2024</date>
// <summary>CitySeed class </summary>

using School.Data.Entities;
using School.Data.Helpers;
using School.DB.Context;

namespace School.DB.Seeds
{
    public class CitySeed : BaseSeed
    {
        public CitySeed(TenantContext context)
            : base(context)
        {

        }

        public override void Init()
        {
            IList<City> cities = new List<City>();

            if (context.City.Count() == 0)
            {
                cities.Add(new City()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Surat",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                cities.Add(new City()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Ahmedabad",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                cities.Add(new City()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Vadodara",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                cities.Add(new City()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Rajkot",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                cities.Add(new City()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Bhavnagar",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                cities.Add(new City()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Jamnagar",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                cities.Add(new City()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Junagadh",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                cities.Add(new City()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Gandhinagar",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                cities.Add(new City()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Anand",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                cities.Add(new City()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Nadiad",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                cities.Add(new City()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Morbi",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                cities.Add(new City()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Surendranagar",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                cities.Add(new City()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Vapi",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                cities.Add(new City()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Bharuch",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                cities.Add(new City()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Mehsana",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                cities.Add(new City()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Godhra",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                cities.Add(new City()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Porbandar",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                cities.Add(new City()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Patan",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                cities.Add(new City()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Amreli",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                cities.Add(new City()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Dahod",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                cities.Add(new City()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Veraval",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                cities.Add(new City()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Gondal",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                cities.Add(new City()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Deesa",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                context.City.AddRange(cities);
                context.SaveChanges();
            }
        }
    }
}
