// <copyright file="StreamSeed.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>02-09-2024</date>
// <summary>StreamSeed class </summary>

using School.Data.Entities;
using School.Data.Helpers;
using School.DB.Context;

namespace School.DB.Seeds
{
    public class StreamSeed : BaseSeed
    {
        public StreamSeed(TenantContext context)
           : base(context)
        {

        }

        public override void Init()
        {
            IList<Streams> streams = new List<Streams>();

            if (context.Streams.Count() == 0)
            {
                streams.Add(new Streams()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Science",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                streams.Add(new Streams()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Commerce",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                streams.Add(new Streams()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Arts",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                context.Streams.AddRange(streams);
                context.SaveChanges();
            }
        }
    }
}
