// <copyright file="MailConfigSeed.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>03-10-2024</date>
// <summary>Mail Configs Seed class </summary>

using School.Data.Entities;
using School.Data.Helpers;
using School.DB.Context;

namespace School.DB.Seeds
{
    public class MailConfigSeed : BaseSeed
    {
        public MailConfigSeed(TenantContext context)
            : base(context)
        {

        }

        public override void Init()
        {
            IList<MailConfigs> mailConfigs = new List<MailConfigs>();

            if (context.MailConfigs.Count() == 0)
            {
                mailConfigs.Add(new MailConfigs()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Mail Password",
                    Code = "PWD",
                    Value = "oryh ygaq goja ctfh",
                    Description = "Email password",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                mailConfigs.Add(new MailConfigs()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Email Port",
                    Code = "PRT",
                    Value = "587",
                    Description = "Email Port.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                mailConfigs.Add(new MailConfigs()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Mail Host",
                    Code = "HST",
                    Value = "smtp.gmail.com",
                    Description = "Email Host",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                mailConfigs.Add(new MailConfigs()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Leave Application",
                    Code = "LVS",
                    Value = "Leave Application",
                    Description = "Leave application subject.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                mailConfigs.Add(new MailConfigs()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Leave Approved",
                    Code = "LAS",
                    Value = "Leave Approved",
                    Description = "Leave Approved subject.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                mailConfigs.Add(new MailConfigs()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Leave Rejected",
                    Code = "LRS",
                    Value = "Leave Rejected",
                    Description = "Leave Rejected subject.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                mailConfigs.Add(new MailConfigs()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Leave Cancelled",
                    Code = "LCS",
                    Value = "Leave Cancelled",
                    Description = "Leave Cancelled subject.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                mailConfigs.Add(new MailConfigs()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Email User name",
                    Code = "USR",
                    Value = "",
                    Description = "Email user name.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                mailConfigs.Add(new MailConfigs()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Resignation Application",
                    Code = "RRS",
                    Value = "Resignation Application",
                    Description = "Resignation Application.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                mailConfigs.Add(new MailConfigs()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Reject Resignation Application",
                    Code = "RDS",
                    Value = "Reject Resignation Application",
                    Description = "Reject Resignation Application.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                mailConfigs.Add(new MailConfigs()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Approve Resignation Application",
                    Code = "RAS",
                    Value = "Approve Resignation Application",
                    Description = "Approve Resignation Application.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                mailConfigs.Add(new MailConfigs()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "User Created",
                    Code = "UCS",
                    Value = "User Created",
                    Description = "User created.",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                mailConfigs.Add(new MailConfigs()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = " Your Account Details Have Been Updated",
                    Code = "UES",
                    Value = " Your Account Details Have Been Updated",
                    Description = " Your Account Details Have Been Updated",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                context.MailConfigs.AddRange(mailConfigs);
                context.SaveChanges();
            }
        }
    }
}
