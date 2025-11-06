// <copyright file="LeaveApplicationVm.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>02-09-2024</date>
// <summary>Represents a record of leave application.</summary>

using School.Data.Entities;

namespace School.Data.ViewModels
{
    public class LeaveApplicationVm : LeaveApplication
    {
        public IEnumerable<LeaveApplicationLink>? LeaveApplicationLink { get; set; }
    }
}
