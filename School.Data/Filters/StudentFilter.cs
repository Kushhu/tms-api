// <copyright file="StudentFilter.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>07-08-2024</date>
// <summary>Student filter</summary>

namespace School.Data.Filters
{
    public class StudentFilter : Filter
    {
        public List<Guid>? ClassIds { get; set; }
        public List<Guid>? SectionIds { get; set; }
        public List<Guid>? StreamIds { get; set; }
        public List<Guid>? MediumIds { get; set; }
        public List<Guid>? DivisionIds { get; set; }
        public List<Guid>? BoardIds { get; set; }
        public List<Guid>? ShiftIds { get; set; }
    }
}
