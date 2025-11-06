// <copyright file="PayrollEmployeeResult.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Kushagra</author>
// <date>28-09-2024</date>
// <summary>Payroll Employees result external fields</summary>

using School.Data.Entities;
using School.Data.Enums;

namespace School.Data.Results
{
    public class PayrollEmployeeResult
    {
        public Guid PayrollEmployeeLinkId { get; set; }
        public PayrollStatus Status { get; set; }
        public int UsedLeaves { get; set; }
        public decimal Salary { get; set; }
        public virtual Employee? Employee { get; set; }
        public PayrollEmployeeResult(Employee employee, PayrollEmployeeLink entity, int approvedLeaves, decimal? salary)
        {
            Employee = employee;
            PayrollEmployeeLinkId = entity.Uid;
            Status = entity.Status;
            UsedLeaves = approvedLeaves;
            Salary = salary ?? 0;
        }
    }
}
