// <copyright file="CategorySeed.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>30-06-2024</date>
// <summary>CategorySeed class </summary>

using School.Data.Entities;
using School.Data.Helpers;
using School.DB.Context;

namespace School.DB.Seeds
{
    public class CategorySeed : BaseSeed
    {
        public CategorySeed(TenantContext context)
            : base(context)
        {

        }

        public override void Init()
        {
            IList<Category> categories = new List<Category>();

            if (context.Cast.Count() == 0)
            {
                categories.Add(new Category()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Scheduled Caste",
                    Code = "SC",
                    Description = "Social groups recognized in the Constitution of India for affirmative action.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                categories.Add(new Category()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Scheduled Tribe",
                    Code = "ST",
                    Description = "Indigenous tribes recognized in the Constitution of India for affirmative action.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                categories.Add(new Category()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Other Backward Class",
                    Code = "OBC",
                    Description = "Socially and educationally disadvantaged groups.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                categories.Add(new Category()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "General",
                    Code = "GEN",
                    Description = "Groups not included in the SC, ST, or OBC categories.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                categories.Add(new Category()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Economically Weaker Section",
                    Code = "EWS",
                    Description = "Economically disadvantaged sections of the General category.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                
                context.Category.AddRange(categories);
                context.SaveChanges();
            }
        }
    }
}
