// <copyright file="ReligionSeed.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>27-06-2024</date>
// <summary>ReligionSeed class </summary>

using School.Data.Entities;
using School.Data.Helpers;
using School.DB.Context;

namespace School.DB.Seeds
{
    public class ReligionSeed : BaseSeed
    {
        public ReligionSeed(TenantContext context)
            : base(context)
        {

        }

        public override void Init()
        {
            IList<Religion> riligions = new List<Religion>();

            if (context.Religion.Count() == 0)
            {
                riligions.Add(new Religion()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Hinduism",
                    Code = "HIN",
                    Description = "The major religion in India, characterized by a variety of beliefs and practices.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                riligions.Add(new Religion()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Islam",
                    Code = "ISL",
                    Description = "A monotheistic Abrahamic faith founded on the teachings of the Prophet Muhammad.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                riligions.Add(new Religion()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Christianity",
                    Code = "CHR",
                    Description = "A monotheistic religion based on the life and teachings of Jesus Christ.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                riligions.Add(new Religion()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Sikhism",
                    Code = "SIK",
                    Description = "A monotheistic religion founded in the Punjab region in the 15th century.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                riligions.Add(new Religion()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Buddhism",
                    Code = "BUD",
                    Description = "A religion based on the teachings of Siddhartha Gautama (Buddha).",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                riligions.Add(new Religion()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Jainism",
                    Code = "JAI",
                    Description = "An ancient Indian religion emphasizing non-violence and asceticism.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                riligions.Add(new Religion()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Zoroastrianism (Parsi)",
                    Code = "PAR",
                    Description = "One of the world's oldest monotheistic religions, founded by the Prophet Zoroaster.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                riligions.Add(new Religion()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Judaism",
                    Code = "JUD",
                    Description = "A monotheistic religion with its spiritual and ethical principles embodied in the Hebrew Bible.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                riligions.Add(new Religion()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Other",
                    Code = "OTH",
                    Description = "Any other religions not listed above.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                context.Religion.AddRange(riligions);
                context.SaveChanges();
            }
        }
    }
}
