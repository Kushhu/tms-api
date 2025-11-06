// <copyright file="PayslipResult.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Kushagra</author>
// <date>20-10-2024</date>
// <summary>Payroll Employees result external fields</summary>

using School.Data.Entities;
using School.Data.Enums;

namespace School.Data.Results
{
    public class PayslipResult
    {
        public List<PayrollComponentLink>? PayrollComponents { get; set; }
        public virtual Employee? Employee { get; set; }
        public virtual Payrolls? Payroll { get; set; }
        public virtual Data.Entities.School? School { get; set; }
        public virtual EmployeeBankDetail? Bank { get; set; }
        public virtual MasterBaseResult? Masters { get; set; }
        public object? Attendance { get; set; }
        public object? Leave { get; set; }
        public PayslipResult(List<PayrollComponentLink> components, Employee employee, EmployeeBankDetail bankDetails, Payrolls payroll, MasterBaseResult masters, Data.Entities.School? school)
        {
            Employee = employee;
            Masters = masters;
            Payroll = payroll;
            PayrollComponents = components;
            School = school;
            Bank = bankDetails;
        }
    }
}
