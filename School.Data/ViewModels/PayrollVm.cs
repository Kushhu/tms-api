// <copyright file="PayrollVm.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Kushagra</author>
// <date>26-09-2024</date>
// <summary>Payrolls external fields</summary>

using School.Data.Entities;

namespace School.Data.ViewModels
{
    public class PayrollVm
    {
        public DateTime? PayDate { get; set; }

        public Guid? PayrollEmployeeId { get; set; }

        public PayrollVm()
        {

        }

        public PayrollVm(Payrolls payroll, PayrollEmployeeLink employee)
        {
            PayDate = payroll.PayDate;
            PayrollEmployeeId = employee.Uid;
        }
    }
}
