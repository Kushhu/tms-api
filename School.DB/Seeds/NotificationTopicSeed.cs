// <copyright file="NotificationTopicSeed.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>16-01-2025</date>
// <summary>NotificationConfigSeed class </summary>

using School.Data.Entities;
using School.Data.Helpers;
using School.DB.Context;

namespace School.DB.Seeds
{
    public class NotificationTopicSeed : BaseSeed
    {
        private Guid TenantId;
        public NotificationTopicSeed(TenantContext context)
            : base(context)
        {

        }

        public void SetTenant(Guid tenantId)
        {
            this.TenantId = tenantId;
        }

        public override void Init()
        {
            IList<NotificationConfig> notificationConfig = new List<NotificationConfig>();

            if (context.NotificationConfig.Count() == 0)
            {
                notificationConfig.Add(new NotificationConfig()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Exam",
                    Code = "EXM",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    TenantId = this.TenantId,
                    IsDeleted = false,
                    IsActive = true,
                });
                notificationConfig.Add(new NotificationConfig()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Result",
                    Code = "RLT",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    TenantId = this.TenantId,
                    IsDeleted = false,
                    IsActive = true,
                });
                notificationConfig.Add(new NotificationConfig()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Announcement",
                    Code = "ANC",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    TenantId = this.TenantId,
                    IsDeleted = false,
                    IsActive = true,
                });
                notificationConfig.Add(new NotificationConfig()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Attendance",
                    Code = "ATD",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    TenantId = this.TenantId,
                    IsDeleted = false,
                    IsActive = true,
                });
                notificationConfig.Add(new NotificationConfig()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Leave",
                    Code = "LEV",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    TenantId = this.TenantId,
                    IsDeleted = false,
                    IsActive = true,
                });

                context.NotificationConfig.AddRange(notificationConfig);
                context.SaveChanges();
            }
        }
    }
}
