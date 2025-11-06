// <copyright file="State.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>27-06-2024</date>
// <summary>Represents a state record.</summary>

namespace School.Data.Entities
{
    public class State : ActiveCreateDeleteUpdate
    {
        public string? Name { get; set; }
        public string? Code { get; set; }
        public string? CountryCode { get; set; }
        public string? CountryName { get; set; }
    }
}
