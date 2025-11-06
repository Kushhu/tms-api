// <copyright file="PayrollEmployeeLink.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Kushagra</author>
// <date>03-09-2024</date>
// <summary>Represents a payroll to employee link class.</summary>

using System.ComponentModel.DataAnnotations;
using School.Data.Enums;

namespace School.Data.Entities
{
    public class PayrollEmployeeLink : ActiveCreateDeleteUpdate
    {

        [Required]
        public Guid PayrollId { get; set; }

        [Required]
        public Guid EmployeeId { get; set; }

        public PayrollStatus Status { get; set; }

        public PayrollEmployeeLink()
        {
        }

        public PayrollEmployeeLink(Payrolls entity, Employee employee)
        {
            this.PayrollId = entity.Uid;
            this.EmployeeId = employee.Uid;
        }
    }
}
