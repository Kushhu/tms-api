// <copyright file="CastSeed.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>30-06-2024</date>
// <summary>CastSeed class </summary>

using School.Data.Entities;
using School.Data.Helpers;
using School.DB.Context;

namespace School.DB.Seeds
{
    public class CastSeed : BaseSeed
    {
        public CastSeed(TenantContext context)
            : base(context)
        {

        }

        public override void Init()
        {
            IList<Cast> casts = new List<Cast>();

            if (context.Cast.Count() == 0)
            {
                casts.Add(new Cast()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Brahmin",
                    Code = "BRH",
                    Description = "Traditionally priests and scholars.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                casts.Add(new Cast()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Kshatriya",
                    Code = "KSH",
                    Description = "Traditionally warriors and rulers.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                casts.Add(new Cast()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Vaishya",
                    Code = "VAI",
                    Description = "Traditionally merchants and traders.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                casts.Add(new Cast()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Shudra",
                    Code = "SHU",
                    Description = "Traditionally laborers and service providers.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                casts.Add(new Cast()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Scheduled Caste (SC)",
                    Code = "SC",
                    Description = "Castes identified in the Constitution of India for affirmative action.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                casts.Add(new Cast()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Scheduled Tribe (ST)",
                    Code = "ST",
                    Description = "Tribes identified in the Constitution of India for affirmative action.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                casts.Add(new Cast()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Other Backward Class (OBC)",
                    Code = "OBC",
                    Description = "Socially and educationally disadvantaged classes.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                casts.Add(new Cast()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "General",
                    Code = "GEN",
                    Description = "Castes not categorized under SC, ST, or OBC.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                context.Cast.AddRange(casts);
                context.SaveChanges();
            }
        }
    }
}
