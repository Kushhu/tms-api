// <copyright file="ClassListFilter.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>24-10-2024</date>
// <summary>Use for class list filter - education year, board, division, medium, subject & stream</summary>

namespace School.Data.Filters
{
    public class ClassListFilter : Filter
    {
        public Guid? BoardId { get; set; }
        public Guid? DivisionId { get; set; }
        public Guid? EducationYearId { get; set; }
        public Guid? MainSubjectId { get; set; }
        public Guid? MediumId { get; set; }
        public Guid? StreamId { get; set; }
    }
}
