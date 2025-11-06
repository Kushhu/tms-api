// <copyright file="PayrollFilter.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Kushagra</author>
// <date>26-09-2024</date>
// <summary>Payrolls filter</summary>

namespace School.Data.Filters
{
    public class PayrollFilter : Filter
    {
        public DateTime? PayDate { get; set; }
        public Guid? PayrollId { get; set; }
        public Guid? PayrollEmployeeLinkId { get; set; }
        public Guid? EmployeeId { get; set; }
        public Guid[]? EmployeesToBePaid { get; set; }
    }
}
