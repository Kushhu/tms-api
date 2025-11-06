using School.Data.Entities;
using School.Data.Enums;
using School.Core.Helper;

namespace School.Data.Helpers
{
    public class EmployeeSalaryComponentGeneration
    {
        public IQueryable<User> users;
        public IQueryable<Salary> salaries;
        public IQueryable<LeaveApplication> leaves;
        public IQueryable<PublicHolidays> holidays;
        public Payrolls payroll;
        public List<SalaryComponents> salaryComponents;
        public PayrollEmployeeLink payrollEmployeeLink;
        public List<SalaryComponents> earnings;
        public List<SalaryComponents> deductions;

        Guid ApprovedLeaveStatusId { get; set; }
        public Guid UserUid { get; set; }
        public Guid TenantId { get; set; }
        public int WorkingDays { get; set; }

        public EmployeeSalaryComponentGeneration()
        {
            this.users = Enumerable.Empty<User>().AsQueryable();
            this.salaries = Enumerable.Empty<Salary>().AsQueryable();
            this.leaves = Enumerable.Empty<LeaveApplication>().AsQueryable();
            this.holidays = Enumerable.Empty<PublicHolidays>().AsQueryable();
            this.salaryComponents = new List<SalaryComponents>();
            this.earnings = new List<SalaryComponents>();
            this.deductions = new List<SalaryComponents>();
            this.payrollEmployeeLink = new PayrollEmployeeLink();
            this.payroll = new Payrolls();
            this.ApprovedLeaveStatusId = Guid.Empty;
            this.UserUid = Guid.Empty;
            this.TenantId = Guid.Empty;
        }

        /// <summary>
        /// Configures the necessary data for salary component calculation.
        /// </summary>
        /// <param name="ApprovedLeaveStatusId">The ID of the approved leave status.</param>
        public void UseConfigurations(Guid ApprovedLeaveStatusId, List<int> workDays)
        {
            this.ApprovedLeaveStatusId = ApprovedLeaveStatusId;
            WorkingDays = Utility.GetMonthWorkingDays(payroll.PayDate, workDays) - holidays.Count();
        }

        /// <summary>
        /// Configures the caller-specific details like user and tenant IDs.
        /// </summary>
        /// <param name="UserUid">The unique identifier of the user.</param>
        /// <param name="TenantId">The unique identifier of the tenant.</param>
        public void UseCallerConfigurations(
            Guid UserUid,
            Guid TenantId
        )
        {
            this.UserUid = UserUid;
            this.TenantId = TenantId;
        }

        #region Employee components calculation

        /// <summary>
        /// Calculates payroll components for each employee based on their salary and specified components.
        /// </summary>
        /// <param name="employees">The collection of employees for whom payroll components need to be calculated.</param>
        /// <returns>A list of payroll component links containing the calculated components.</returns>
        public async Task<IEnumerable<PayrollComponentLink>> CalculatePayrolls(IEnumerable<PayrollEmployeeLink> employees)
        {
            if (!employees.Any()) await Task.CompletedTask;

            var tasks = new List<Task<List<PayrollComponentLink>>>();

            foreach (var employee in employees)
            {
                decimal? salary = DecryptSalary(employee.EmployeeId);
                if (!salary.HasValue) continue;

                User empsUser = this.users.FirstOrDefault(user => user.InfoId == employee.EmployeeId) ?? new User();
                if (empsUser == null) continue;

                decimal deductedSalary = await CalculateSalaryFromWorkDays(empsUser.Uid, salary.Value);

                tasks.Add(Task.Run(() => CalculateComponents(employee, deductedSalary)));
            }

            List<PayrollComponentLink>[] results = await Task.WhenAll(tasks);
            return results.SelectMany(result => result).ToList();
        }

        /// <summary>
        /// Partitions the salary components into earnings and deductions based on their type.
        /// </summary>
        public void PartitionComponentsByType()
        {
            if (this.salaryComponents.Count == 0) return;
            this.earnings = GetComponentByType(salaryComponents, SalaryComponentType.Earning);
            this.deductions = GetComponentByType(salaryComponents, SalaryComponentType.Deduction);
        }

        /// <summary>
        /// Calculates the payroll components (earnings and deductions) for an employee.
        /// </summary>
        /// <param name="employee">The payroll employee link containing the employee details.</param>
        /// <param name="salary">The salary of the employee after deductions for workdays.</param>
        /// <returns>A list of payroll component links for the employee.</returns>
        public List<PayrollComponentLink> CalculateComponents(PayrollEmployeeLink employee, decimal salary)
        {
            List<PayrollComponentLink> earning = EarningOperationsToBePerformed(employee, salary, this.earnings);
            List<PayrollComponentLink> deduction = DeductionsOperationsToBePerformed(employee, salary, this.deductions);
            return [.. earning, .. deduction];
        }

        /// <summary>
        /// Calculates the employee's salary after accounting for approved leave days and the number of workdays in the month.
        /// </summary>
        /// <param name="userId">The unique identifier of the user (employee).</param>
        /// <param name="salary">The gross salary of the employee.</param>
        /// <returns>The adjusted salary after accounting for workdays and leave.</returns>
        public async Task<decimal> CalculateSalaryFromWorkDays(Guid userId, decimal salary)
        {
            int empCurrentMonthLeaves = leaves.Where(leave => leave.UserId == userId
                                                           && this.payroll.PayDate.Year == leave.StartDate.Year
                                                           && this.payroll.PayDate.Year == leave.EndDate.Year
                                                           && this.payroll.PayDate.Month == leave.StartDate.Month
                                                           && this.payroll.PayDate.Month == leave.EndDate.Month
                                                           && leave.StatusId == this.ApprovedLeaveStatusId)
                                              .Sum(leave => leave.Days);

            await Task.CompletedTask;
            return Decimal.Round((this.WorkingDays - empCurrentMonthLeaves) * salary / this.WorkingDays, 2);
        }

        /// <summary>
        /// Checks if two dates are in the same month and year.
        /// </summary>
        /// <param name="date1">The first date to compare.</param>
        /// <param name="date2">The second date to compare.</param>
        /// <returns>True if both dates are in the same month and year, otherwise false.</returns>
        public bool AreSameMonthAndYear(DateTime date1, DateTime date2)
        {
            return date1.Year == date2.Year && date1.Month == date2.Month;
        }

        /// <summary>
        /// Performs business logic for earning operations to be calculated.
        /// </summary>
        /// <param name="employee">The payroll employee link.</param>
        /// <param name="salary">The salary of the employee.</param>
        /// <param name="components">The list of salary components of type "Earning".</param>
        /// <returns>A list of payroll component links for the earnings.</returns>
        public List<PayrollComponentLink> EarningOperationsToBePerformed(PayrollEmployeeLink employee, decimal salary, List<SalaryComponents> components)
        {
            List<PayrollComponentLink> earnings = new List<PayrollComponentLink>();
            earnings = CheckForBaseToDeriveSalaryAmount(employee, components, earnings, salary);
            return earnings;
        }

        /// <summary>
        /// Performs deductions calculation for the payroll.
        /// </summary>
        /// <param name="employee">The payroll employee link.</param>
        /// <param name="salary">The gross salary of the employee.</param>
        /// <param name="components">The list of salary components of type "Deduction".</param>
        /// <returns>A list of payroll component links for deductions.</returns>
        public List<PayrollComponentLink> DeductionsOperationsToBePerformed(PayrollEmployeeLink employee, decimal grossSalary, List<SalaryComponents> components)
        {
            List<PayrollComponentLink> deductions = new List<PayrollComponentLink>();
            deductions = CheckForBaseToDeriveSalaryAmount(employee, components, deductions, grossSalary);
            return deductions;
        }

        #endregion

        #region Private calculation functions

        /// <summary>
        /// Checks salary components to derive amounts based on predefined base components and returns the corresponding payroll links.
        /// </summary>
        /// <param name="employee">The payroll employee link.</param>
        /// <param name="components">The list of salary components.</param>
        /// <param name="PreGenCompnents">A list to hold pre-generated payroll components.</param>
        /// <param name="salary">The salary used for the calculation.</param>
        /// <returns>A list of payroll component links based on the derived amounts.</returns>
        public List<PayrollComponentLink> CheckForBaseToDeriveSalaryAmount(PayrollEmployeeLink employee, List<SalaryComponents> components, List<PayrollComponentLink> PreGenCompnents, decimal salary)
        {
            Guid GrossUid = FindComponentByCode(salaryComponents, "GROSS").Uid;
            foreach (var component in components)
            {
                if (component.Base == GrossUid)
                {
                    decimal amount = UseCalculationMethod(component)(salary);
                    PreGenCompnents.Add(ToPayrollComponentServiceLink(employee, component, amount));
                    continue;
                }

                PayrollComponentLink HasPreGeneratedPayComponent = PreGenCompnents.Find((c) => c.ComponentId == component.Base) ?? new PayrollComponentLink();
                SalaryComponents PreComponentBase = components.Find(component => component.Uid == HasPreGeneratedPayComponent.ComponentId) ?? new SalaryComponents();

                if (component.Base == PreComponentBase.Uid)
                {
                    decimal amount = UseCalculationMethod(component)(HasPreGeneratedPayComponent.Amount);
                    PreGenCompnents.Add(ToPayrollComponentServiceLink(employee, component, amount));
                }
            }
            return PreGenCompnents;
        }

        /// <summary>
        /// Retrieves salary components by their type (Earning or Deduction).
        /// </summary>
        /// <param name="components">The list of salary components.</param>
        /// <param name="type">The component type (Earning or Deduction).</param>
        /// <returns>A list of salary components of the specified type.</returns>
        public static List<SalaryComponents> GetComponentByType(List<SalaryComponents> components, SalaryComponentType type)
        {
            return components.Where((comp) => comp.ComponentType.Equals(type)).OrderBy(comp => comp.SortIndex).ToList();
        }

        /// <summary>
        /// Aggregates the total salary from a list of payroll component links.
        /// </summary>
        /// <param name="components">The list of payroll component links.</param>
        /// <returns>The total aggregated salary.</returns>
        public static decimal AggregateSalary(List<PayrollComponentLink> components)
        {
            return components.Sum(comp => comp.Amount);
        }

        /// <summary>
        /// Decrypts the salary for an employee based on the stored encrypted salary field.
        /// </summary>
        /// <param name="employeeId">The unique identifier of the employee.</param>
        /// <returns>The decrypted salary if available, otherwise null.</returns>
        public decimal? DecryptSalary(Guid employeeId)
        {
            Salary empSalary = this.salaries
                                  .Where(salary => !salary.IsDeleted)
                                  .FirstOrDefault(salary => salary.EmployeeId == employeeId)
                                ?? new Salary();
            if (string.IsNullOrEmpty(empSalary.Gross)) return null;
            return Int32.Parse(Security.Decrypt(empSalary.Gross));
        }

        /// <summary>
        /// Creates a payroll component link object.
        /// </summary>
        /// <param name="entity">The payroll employee link entity.</param>
        /// <param name="component">The salary component.</param>
        /// <param name="amount">The amount to be associated with the component.</param>
        /// <returns>A new payroll component link object.</returns>
        public PayrollComponentLink ToPayrollComponentServiceLink(PayrollEmployeeLink entity, SalaryComponents component, decimal amount)
        {
            return new PayrollComponentLink(entity, component, amount)
            {
                Uid = Guid.NewGuid(),
                CreatedBy = this.UserUid,
                CreatedOn = Utility.GetCurrentDateTime(),
                UpdatedOn = Utility.GetCurrentDateTime(),
                UpdatedBy = this.UserUid,
                TenantId = this.TenantId,
                IsActive = true,
                DeletedOn = null
            };
        }

        /// <summary>
        /// Finds a salary component by its code.
        /// </summary>
        /// <param name="components">The list of salary components.</param>
        /// <param name="code">The component code to search for.</param>
        /// <returns>The salary component matching the provided code.</returns>
        public static SalaryComponents FindComponentByCode(List<SalaryComponents> components, string code)
        {
            return components.Find(component => component.Code.Equals(code)) ?? new SalaryComponents();
        }

        /// <summary>
        /// Returns the appropriate calculation method for a salary component based on its value type.
        /// </summary>
        /// <param name="component">The salary component for which the calculation method is needed.</param>
        /// <returns>A function that calculates the amount for the given component.</returns>
        public static Func<decimal, decimal> UseCalculationMethod(SalaryComponents component)
        {
            return component.ValueType ? (Amount) => Amount * ((decimal)component.Value / 100) : (Amount) => component.Value;
        }

        #endregion
    }
}
