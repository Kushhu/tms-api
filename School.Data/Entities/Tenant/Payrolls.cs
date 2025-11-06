
// <copyright file="Payrolls.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Kushagra</author>
// <date>25-09-2024</date>
// <summary>Represents a Payrolls class.</summary>

using System.ComponentModel.DataAnnotations;

namespace School.Data.Entities
{
    public class Payrolls : ActiveCreateDeleteUpdate
    {
        [Required]
        public DateTime PayDate { get; set; }
    }
}
