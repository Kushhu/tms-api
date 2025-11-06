// <copyright file="Country.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>04-07-2024</date>
// <summary>Represents a Country record.</summary>

namespace School.Data.Entities
{
    public class Country : ActiveCreateDeleteUpdate
    {
        public string? Name { get; set; }
        public string? IsoCode { get; set; }
        public string? Currency {  get; set; }
        public string? CountryCode { get; set; }
    }
}
