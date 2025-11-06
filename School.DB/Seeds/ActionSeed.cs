// <copyright file="ActionSeed.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2025 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>00-04-2025</date>
// <summary>ActionSeed class </summary>

using School.Data.Constants;
using School.Data.Helpers;
using School.DB.Context;

namespace School.DB.Seeds
{
    public class ActionSeed : BaseSeed
    {
        public ActionSeed(TenantContext context)
            : base(context)
        {

        }

        public override void Init()
        {
            IList<Data.Entities.Action> actions = new List<Data.Entities.Action>();

            if (context.Action.Count() == 0)
            {
                actions.Add(new Data.Entities.Action()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Add",
                    Code = ActionCode.Add,
                    Description = "",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                actions.Add(new Data.Entities.Action()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Approve",
                    Code = ActionCode.Approve,
                    Description = "",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                actions.Add(new Data.Entities.Action()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Cancel",
                    Code = ActionCode.Cancel,
                    Description = "",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                actions.Add(new Data.Entities.Action()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Delete",
                    Code = ActionCode.Delete,
                    Description = "",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                actions.Add(new Data.Entities.Action()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Edit row",
                    Code = ActionCode.EditRow,
                    Description = "",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                actions.Add(new Data.Entities.Action()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Filter",
                    Code = ActionCode.Filter,
                    Description = "",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                actions.Add(new Data.Entities.Action()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Info",
                    Code = ActionCode.Info,
                    Description = "",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                actions.Add(new Data.Entities.Action()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Pay",
                    Code = ActionCode.Pay,
                    Description = "",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                actions.Add(new Data.Entities.Action()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Reject",
                    Code = ActionCode.Reject,
                    Description = "",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                actions.Add(new Data.Entities.Action()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Search",
                    Code = ActionCode.Search,
                    Description = "",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                actions.Add(new Data.Entities.Action()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Update",
                    Code = ActionCode.Update,
                    Description = "",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                actions.Add(new Data.Entities.Action()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Upload",
                    Code = ActionCode.Upload,
                    Description = "",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                actions.Add(new Data.Entities.Action()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "User",
                    Code = ActionCode.User,
                    Description = "",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                actions.Add(new Data.Entities.Action()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "View",
                    Code = ActionCode.View,
                    Description = "",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                context.Action.AddRange(actions);
                context.SaveChanges();
            }
        }
    }
}
