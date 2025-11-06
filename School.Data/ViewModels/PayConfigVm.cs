
// <copyright file="PayConfigVm.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Kushagra</author>
// <date>15-10-2024</date>
// <summary>Represents a record of pay configs.</summary>

using School.Data.Entities;

namespace School.Data.ViewModels
{
    public class PayConfigVm
    {
        public IEnumerable<PayConfig>? Configs { get; set; }
    }
}