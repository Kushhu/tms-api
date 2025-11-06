// <copyright file="ClassSessionDayLink.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>10-06-2024</date>
// <summary>Represents a sessions link record of class.</summary>

namespace School.Data.Entities
{
    public class ClassSessionDayLink : ActiveCreateDeleteUpdate
    {
        public string? StartTime { get; set; }

        public string? EndTime { get; set; }

        public Guid TeacherId { get; set; }

        public Guid SubjectId { get; set; }

        public string? Day { get; set; }

        public Guid ClassSessionId { get; set; }
        public Guid? ShiftId { get; set; }
    }
}
