// <copyright file="ClassStudentLinkHistory.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>10-06-2024</date>
// <summary>Represents a record of histry of class student link.</summary>

namespace School.Data.Entities
{
    public class ClassStudentLinkHistory : ActiveCreateDeleteUpdate
    {
        public Guid StudentId { get; set; }
        public Guid ClassId { get; set; }
        public Guid ClassStudentLinkId { get; set; }
        public decimal ClassFee { get; set; }
        public decimal FeeDiscount { get; set; }
        public Guid EducationYearId { get; set; }
        public Guid ClassShiftLinkId { get; set; }
    }
}
