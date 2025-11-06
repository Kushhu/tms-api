// <copyright file="ResultTypeSeed.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Prerak</author>
// <date>23-07-2024</date>
// <summary>ResultTypeSeed class </summary>


using School.Data.Entities;
using School.DB.Context;
using School.Data.Helpers;

namespace School.DB.Seeds
{
    public class ResultTypeSeed : BaseSeed
    {
        public ResultTypeSeed(TenantContext context)
       : base(context) { }

        public override void Init()
        {
            IList<ResultType> resulttypes = new List<ResultType>();

            if (context.ResultType.Count() == 0)
            {
                resulttypes.Add(new ResultType()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Percentage",
                    Code = "PER",
                    Description = "Percentage",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                resulttypes.Add(new ResultType()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "CGPA",
                    Code = "CGP",
                    Description = "CGPA",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                context.ResultType.AddRange(resulttypes);
                context.SaveChanges();
            }
        }

    }
}
