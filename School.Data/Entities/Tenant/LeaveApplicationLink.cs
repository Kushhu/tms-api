// <copyright file="LeaveApplicationLink.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>02-09-2024</date>
// <summary>Represents a LeaveApplicationLink class.</summary>

namespace School.Data.Entities
{
    public class LeaveApplicationLink : ActiveCreateDeleteUpdate
    {
        public Guid LeaveApplicationId { get; set; }
        public DateTime DateOfLeave { get; set; }
        public Guid TimeSlotId { get; set; }

    }
}
