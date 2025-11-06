// <copyright file="District.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>04-07-2024</date>
// <summary>Represents a district record.</summary>

namespace School.Data.Entities
{
    public class District : ActiveCreateDeleteUpdate
    {
        public string? Name { get; set; }
        public string? Code { get; set; }
        public string? StateCode { get; set; }
        public string? StateName { get; set; }
        public string? CountryCode { get; set; }
        public string? CountryName { get; set;}
    }
}
