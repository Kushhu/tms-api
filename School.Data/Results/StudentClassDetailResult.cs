// <copyright file="StudentClassDetailResult.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2025 All Rights Reserved
// </copyright>
// <author>Yash</author>
// <date>22-04-2025</date>
// <summary>Students class detail result</summary>

using School.Data.Entities;

namespace School.Data.Results
{
    public class StudentClassDetailResult
    {
        public Class Class { get; set; } = null!;
        public Section Section { get; set; } = null!;
    }
}
