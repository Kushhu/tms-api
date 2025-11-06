// <copyright file="StudentFeeFilter.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>26-11-2024</date>
// <summary>class fee filter external fields</summary>

namespace School.Data.Filters
{
    public class StudentFeeFilter : Filter
    {
        public Guid StudentId { get; set; }
        public Guid EducationYearId { get; set; }
        public Guid ClassId { get; set; }
    }
}
