// <copyright file="LeaveStatusVm.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>23-09-2024</date>
// <summary>Leave Status change class</summary>

namespace School.Data.ViewModels
{
    public class LeaveStatusVm
    {
        public Guid Uid { get; set; }
        public Guid StatusId { get; set; }
        public string? CancelReason { get; set; }
        public Guid CancelBy { get; set; }
    }
}
