// <copyright file="ExamGradeSeed.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2025 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>31-03-2025</date>
// <summary>ExamGradeSeed class </summary>

using School.Data.Entities;
using School.Data.Helpers;
using School.DB.Context;

namespace School.DB.Seeds
{
    public class ExamGradeSeed : BaseSeed
    {
        public ExamGradeSeed(TenantContext context)
            : base(context)
        {

        }

        public override void Init()
        {
            IList<ExamGrade> examGrades = new List<ExamGrade>();

            if (context.ExamGrade.Count() == 0)
            {
                examGrades.Add(new ExamGrade()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "A+",
                    GPA = 5,
                    PercentFrom = 80,
                    PercentTo = 100,
                    GPAFrom =  5,
                    GPATo = 5.99,
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                examGrades.Add(new ExamGrade()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "A",
                    GPA = 4,
                    PercentFrom = 70,
                    PercentTo = 79.99,
                    GPAFrom = 4,
                    GPATo = 4.99,
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                examGrades.Add(new ExamGrade()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "A-",
                    GPA = 3.5,
                    PercentFrom = 60,
                    PercentTo = 69.99,
                    GPAFrom = 3,
                    GPATo = 3.99,
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                examGrades.Add(new ExamGrade()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "B",
                    GPA = 3,
                    PercentFrom = 50,
                    PercentTo = 59.99,
                    GPAFrom = 3,
                    GPATo = 3.49,
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                examGrades.Add(new ExamGrade()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "C",
                    GPA = 2,
                    PercentFrom = 40,
                    PercentTo = 49.99,
                    GPAFrom = 2,
                    GPATo = 2.99,
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                examGrades.Add(new ExamGrade()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "D",
                    GPA = 1,
                    PercentFrom = 33,
                    PercentTo = 39.99,
                    GPAFrom = 1,
                    GPATo = 1.99,
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                examGrades.Add(new ExamGrade()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "F",
                    GPA = 0,
                    PercentFrom = 0,
                    PercentTo = 32.99,
                    GPAFrom = 0,
                    GPATo = 0.99,
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                context.ExamGrade.AddRange(examGrades);
                context.SaveChanges();
            }
        }
    }
}
