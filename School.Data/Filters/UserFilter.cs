// <copyright file="UserFilter.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>29-11-2024</date>
// <summary>User filter</summary>

namespace School.Data.Filters
{
    public class UserFilter : Filter
    {
        public Guid? InfoId { get; set; }
        public Guid? SchoolId { get; set; }
        public string? Role { get; set; }
    }
}
