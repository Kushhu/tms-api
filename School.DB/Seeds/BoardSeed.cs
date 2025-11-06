// <copyright file="BoardSeed.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>02-09-2024</date>
// <summary>Board seed </summary>

using School.Data.Entities;
using School.Data.Helpers;
using School.DB.Context;

namespace School.DB.Seeds
{
    public class BoardSeed : BaseSeed
    {
        public BoardSeed(TenantContext context)
           : base(context)
        {

        }

        public override void Init()
        {
            IList<Board> boards = new List<Board>();

            if (context.Board.Count() == 0)
            {
                boards.Add(new Board()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "GSEB",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                
                context.Board.AddRange(boards);
                context.SaveChanges();
            }
        }
    }
}
