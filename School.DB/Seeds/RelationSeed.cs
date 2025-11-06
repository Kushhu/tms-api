// <copyright file="RelationSeed.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Prerak</author>
// <date>23-07-2024</date>
// <summary>RelationSeed class </summary>


using School.Data.Entities;
using School.DB.Context;
using School.Data.Helpers;

namespace School.DB.Seeds
{
    public class RelationSeed : BaseSeed
    {

        public RelationSeed(TenantContext context)
            :base (context) { }

        public override void Init()
        {
            IList<Relation> relations = new List<Relation>();

            if (context.Relation.Count()==0)
            {
                relations.Add(new Relation()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Spouse",
                    Code = "SPO",
                    Description = "Husband or wife.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                relations.Add(new Relation()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Parent",
                    Code = "PAR",
                    Description = "Mother or father.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                relations.Add(new Relation()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Sibling",
                    Code = "SIB",
                    Description = "Brother or sister.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                relations.Add(new Relation()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Child",
                    Code = "CHD",
                    Description = "Son or daughter.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                relations.Add(new Relation()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Grandparent",
                    Code = "GPR",
                    Description = "Grandmother or grandfather.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                relations.Add(new Relation()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Guardian",
                    Code = "GRD",
                    Description = "Legal guardian responsible for care.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                relations.Add(new Relation()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Aunt",
                    Code = "AUN",
                    Description = "Sister of one's parent.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                relations.Add(new Relation()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Uncle",
                    Code = "UNC",
                    Description = "Brother of one's parent.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                relations.Add(new Relation()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Cousin",
                    Code = "COU",
                    Description = "Child of one's aunt or uncle.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                relations.Add(new Relation()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Niece",
                    Code = "NIE",
                    Description = "Daughter of one's sibling.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                relations.Add(new Relation()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Nephew",
                    Code = "NEP",
                    Description = "Son of one's sibling.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                relations.Add(new Relation()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "In-law",
                    Code = "INL",
                    Description = "Relative by marriage (e.g., mother-in-law, father-in-law).",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                relations.Add(new Relation()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Partner",
                    Code = "PRN",
                    Description = "Significant other in a romantic relationship.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                relations.Add(new Relation()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Friend",
                    Code = "FRI",
                    Description = "Close personal friend who can be contacted in emergencies.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                relations.Add(new Relation()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Other",
                    Code = "OTH",
                    Description = "Any other person not covered by the above categories.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });


                context.Relation.AddRange(relations);
                context.SaveChanges();
            }
        }
    }
}
