// <copyright file="PageComponentSeed.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>04-07-2024</date>
// <summary>PageComponentSeed class </summary>

using School.Data.Constants;
using School.Data.Entities;
using School.Data.Helpers;
using School.DB.Context;

namespace School.DB.Seeds
{
    public class PageComponentSeed : BaseSeed
    {
        public PageComponentSeed(TenantContext context)
            : base(context)
        {

        }

        public override void Init()
        {
            IList<PageComponent> pageComponent = new List<PageComponent>();

            if (context.Gender.Count() == 0)
            {
                pageComponent.Add(new PageComponent()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Attendance",
                    Code = PageComponentsCode.Attendance,
                    Description = "",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                pageComponent.Add(new PageComponent()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Bank Details",
                    Code = PageComponentsCode.BankDetails,
                    Description = "",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                pageComponent.Add(new PageComponent()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Detail",
                    Code = "DTAIL",
                    Description = "",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                pageComponent.Add(new PageComponent()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Disablity",
                    Code = PageComponentsCode.Disablity,
                    Description = "",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                pageComponent.Add(new PageComponent()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Document",
                    Code = PageComponentsCode.Document,
                    Description = "",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                pageComponent.Add(new PageComponent()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Education Histroy",
                    Code = PageComponentsCode.EducationHistory,
                    Description = "",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                pageComponent.Add(new PageComponent()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Exam",
                    Code = PageComponentsCode.Exam,
                    Description = "",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                pageComponent.Add(new PageComponent()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Experiance",
                    Code = PageComponentsCode.Experiance,
                    Description = "",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                pageComponent.Add(new PageComponent()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Fee",
                    Code = PageComponentsCode.Fee,
                    Description = "",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                pageComponent.Add(new PageComponent()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Finacncial Year",
                    Code = PageComponentsCode.FinancialYear,
                    Description = "",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                pageComponent.Add(new PageComponent()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Gaurdian",
                    Code = PageComponentsCode.Guardian,
                    Description = "",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                pageComponent.Add(new PageComponent()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "List",
                    Code = PageComponentsCode.List,
                    Description = "",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                pageComponent.Add(new PageComponent()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Overview",
                    Code = PageComponentsCode.Overview,
                    Description = "",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                pageComponent.Add(new PageComponent()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Previous School",
                    Code = PageComponentsCode.PreviousSchool,
                    Description = "",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                pageComponent.Add(new PageComponent()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Result",
                    Code = PageComponentsCode.Result,
                    Description = "",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                pageComponent.Add(new PageComponent()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Salary",
                    Code = PageComponentsCode.Salary,
                    Description = "",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                pageComponent.Add(new PageComponent()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Salary Components",
                    Code = PageComponentsCode.SalaryComponents,
                    Description = "",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                pageComponent.Add(new PageComponent()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Shifts",
                    Code = PageComponentsCode.Shifts,
                    Description = "",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                pageComponent.Add(new PageComponent()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Student",
                    Code = PageComponentsCode.Student,
                    Description = "",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                pageComponent.Add(new PageComponent()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Subjects",
                    Code = PageComponentsCode.Subjects,
                    Description = "",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                context.PageComponent.AddRange(pageComponent);
                context.SaveChanges();
            }
        }
    }
}
