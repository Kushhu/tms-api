// <copyright file="ClassDetailResult.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Kushagra</author>
// <date>02-12-2024</date>
// <summary>Class Detail result external fields</summary>

using School.Data.Entities;

namespace School.Data.Results
{
    public class ClassDetailResult
    {
        public Class Class { get; set; }
        public EducationYear EducationYear { get; set; }
        public Shift Shift { get; set; }
        public Section Section { get; set; }
        public ClassShiftLink ClassShiftLink { get; set; }
        public Student Student { get; set; }

    }
}
