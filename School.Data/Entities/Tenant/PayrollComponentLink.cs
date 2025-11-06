// <copyright file="PayrollComponentLink.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Kushagra</author>
// <date>25-08-2024</date>
// <summary>Represents a payroll to component link class.</summary>

using System.ComponentModel.DataAnnotations;

namespace School.Data.Entities
{
    public class PayrollComponentLink : ActiveCreateDeleteUpdate
    {
        [Required]
        public Guid PayrollEmployeeLinkId { get; set; }

        [Required]
        public Guid ComponentId { get; set; }

        [Required]
        public bool ValueType { get; set; }

        [Required]
        public decimal Value { get; set; }

        [Required]
        public decimal Amount { get; set; }

        public PayrollComponentLink()
        {
        }

        public PayrollComponentLink(PayrollEmployeeLink entity, SalaryComponents component, decimal amount)
        {
            this.ComponentId = component.Uid;
            this.PayrollEmployeeLinkId = entity.Uid;
            this.ValueType = component.ValueType;
            this.Value = component.Value;
            this.Amount = amount;
        }
    }
}
