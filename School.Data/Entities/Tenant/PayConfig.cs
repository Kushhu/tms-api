// <copyright file="PayConfig.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Kushagra</author>
// <date>08-10-2024</date>
// <summary>Represents a Payroll Config.</summary>

namespace School.Data.Entities
{
    public class PayConfig : ActiveCreateDeleteUpdate
    {
        public string? Key { get; set; }
        public string? Value { get; set; }
        public string? Code { get; set; }
    }
}
