// <copyright file="PayrollService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Kushagra</author>
// <date>26-09-2024</date>
// <summary>Implementation of class subject operation</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Queries;
using School.Data.Results;
using School.Data.Enums;
using School.DB.Context;
using School.JWT;
using School.Repository;
using School.Tenant.Service.Services.Interface;
using School.Core.Helper;
using School.Data.Helpers;
using School.Data.Responses;
using School.Data.Constants;
using Hangfire;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using System.Net;
using School.Data.ViewModels;

namespace School.Tenant.Service.Services.Implementation
{
    /// <summary>
    /// Implementation of the payroll service that handles payroll operations for employees.
    /// </summary>
    public class PayrollService : VmService<Payrolls, Payrolls, PayrollFilter, Result<Payrolls>>, IPayrollService
    {
        #region 'Declaration'
        private readonly IEmployeeService _employeeService;
        private readonly ISalaryComponentService _salaryComponentService;
        private readonly ISalaryService _salaryService;
        private readonly IPayrollEmployeeService _payrollEmployeeService;
        private readonly IPayConfigService _payConfigService;
        private readonly EmployeeSalaryComponentGeneration salaryComponentCalculator;
        private readonly IUserService _userService;
        private readonly ILeaveApplicationService _leaveApplicationService;
        private readonly ILeaveStatusService _leaveStatusService;
        private readonly ILeaveTypeService _leaveTypeService;
        private readonly IPayrollComponentService _payrollComponentService;
        private readonly IMasterBaseService _masterbaseservice;
        private readonly IPublicHolidaysService _holidayService;
        private readonly IEmployeeBankDetailService _bankService;
        private readonly ISchoolService _schoolService;
        #endregion

        #region 'Constructor'
        public PayrollService(
            IRepository<Payrolls, TenantContext> payrollRepositiory,
            ICallerService callerService,
            IEmployeeService employeeService,
            ISalaryComponentService salaryComponentService,
            ISalaryService salaryService,
            IPayrollEmployeeService payrollEmployeeService,
            IPayConfigService payConfigService,
            IUserService userService,
            ILeaveApplicationService leaveApplicationService,
            ILeaveStatusService leaveStatusService,
            ILeaveTypeService leaveTypeService,
            IPayrollComponentService payrollComponentService,
            IMasterBaseService masterbaseservice,
            IPublicHolidaysService holidayService,
            ISchoolService schoolService,
            IEmployeeBankDetailService bankService
        ) : base(payrollRepositiory, callerService)
        {
            _employeeService = employeeService;
            _salaryComponentService = salaryComponentService;
            _salaryService = salaryService;
            _payrollEmployeeService = payrollEmployeeService;
            _payConfigService = payConfigService;
            _userService = userService;
            _leaveApplicationService = leaveApplicationService;
            _leaveStatusService = leaveStatusService;
            _leaveTypeService = leaveTypeService;
            _payrollComponentService = payrollComponentService;
            _masterbaseservice = masterbaseservice;
            _holidayService = holidayService;
            _schoolService = schoolService;
            _bankService = bankService;
            salaryComponentCalculator = new EmployeeSalaryComponentGeneration();
        }
        #endregion

        #region 'Get'

        /// <summary>
        /// Retrieves a list of payroll entries based on the provided filter criteria. 
        /// Supports filtering, sorting, and paging of the payroll entries.
        /// </summary>
        /// <param name="filter">The filter object containing search criteria, sorting options, and paging details.</param>
        /// <returns>A <see cref="Result{Payrolls}"/> object containing the filtered and paged payroll entries.</returns>
        public override async Task<Result<Payrolls>> GetListAsync(PayrollFilter filter)
        {
            IQueryable<Payrolls> query = (await GetAll())
                                                .Contains<Payrolls>(filter, WhereContains)
                                                .Sort<Payrolls>(filter);

            return new Result<Payrolls>(
                totalCount: query.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: query.Paging<Payrolls>(filter));
        }

        /// <summary>
        /// Retrieves all payroll records for the current tenant. 
        /// Only includes records that are not marked as deleted.
        /// </summary>
        /// <returns>An <see cref="IQueryable{Payrolls}"/> collection of all payrolls for the current tenant.</returns>
        public override async Task<IQueryable<Payrolls>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.Payrolls.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filters the payroll entries by the specified keyword (UID) for search functionality.
        /// </summary>
        /// <param name="query">The <see cref="IQueryable{Payrolls}"/> collection of payrolls to filter.</param>
        /// <param name="k">The keyword to search within the payroll records.</param>
        /// <returns>An <see cref="IQueryable{Payrolls}"/> that contains only the payroll entries matching the search keyword.</returns>
        public override IQueryable<Payrolls> WhereContains(IQueryable<Payrolls> query, string k)
        {
            return query.Where(x => (
                x.Uid.ToString()!.Contains(k)
            ));
        }

        /// <summary>
        /// Retrieves and calculates the salary components for an employee based on the given salary amount.
        /// </summary>
        /// <param name="salary">The base salary used to calculate the payroll components.</param>
        /// <returns>A response containing a list of <see cref="PayrollComponentLink"/> objects, representing the calculated salary components.</returns>
        public async Task<Response<List<PayrollComponentLink>>> GetSalaryCalculation(decimal salary)
        {
            ArgumentNullException.ThrowIfNullOrEmpty(salary.ToString());

            salaryComponentCalculator.salaryComponents = await GetAllSalaryComponents();
            salaryComponentCalculator.PartitionComponentsByType();
            List<PayrollComponentLink> result = salaryComponentCalculator.CalculateComponents(new PayrollEmployeeLink(), salary);
            return new Response<List<PayrollComponentLink>>(true, HttpStatusCode.OK, result);
        }

        /// <summary>
        /// MARK: Get Employees
        /// Retrieves a list of employees associated with a specific payroll record, based on the filter criteria.
        /// This method also aggregates leave details and calculates the total approved leave days for each employee.
        /// </summary>
        /// <param name="filter">The filter object to specify the payroll ID and pagination details.</param>
        /// <returns>A <see cref="Response{Result{PayrollEmployeeResult}}"/> containing a paged result of employee payroll details.</returns>
        public async Task<Response<Result<PayrollEmployeeResult>>> GetEmployees(PayrollFilter filter)
        {
            if (!filter.PayrollId.HasValue)
            {
                await Task.CompletedTask;
                return new Response<Result<PayrollEmployeeResult>>(Status.Succeeded, System.Net.HttpStatusCode.OK);
            }

            Payrolls payroll = (await GetAll()).FirstOrDefault(payroll => payroll.Uid.Equals(filter.PayrollId)) ?? new Payrolls();
            IQueryable<PayrollEmployeeLink> allPayeeEmployees = await _payrollEmployeeService.Where(employee => !employee.IsDeleted && employee.TenantId.Equals(_callerService.TenantId) && employee.PayrollId.Equals(filter.PayrollId));
            IEnumerable<PayrollEmployeeLink> payrollEmployeeLink = allPayeeEmployees.Paging(filter).AsEnumerable();

            if (!payrollEmployeeLink.Any())
            {
                await Task.CompletedTask;
                return new Response<Result<PayrollEmployeeResult>>(Status.Succeeded, System.Net.HttpStatusCode.OK, Message.NotFound);
            }

            IQueryable<Employee> employees = await GetAllEmployees();
            if (!string.IsNullOrEmpty(filter.Query))
            {
                employees = _employeeService.WhereContains(employees, filter.Query);
            }

            IEnumerable<LeaveApplication> leaves = (await _leaveApplicationService.GetAllAsync()).Where(leave=>leave.TenantId.Equals(_callerService.TenantId));
            IQueryable<User> users = (await _userService.GetAllAsync()).AsQueryable();
            IQueryable<Salary> salaries = (await _salaryService.GetAllAsync()).AsQueryable();

            LeaveStatus ApprovedLeaveStatus = (await _leaveStatusService.GetAllAsync()).FirstOrDefault(status => status.Code == "APR") ?? new LeaveStatus();

            var addDetails = from empLink in payrollEmployeeLink.AsEnumerable()
                             join employee in employees on empLink.EmployeeId equals employee.Uid
                             join leave in leaves on GetUserId(users, employee.Uid) equals leave.UserId into empLeaves
                             let cuurentMonthLeaves = empLeaves.Where(leave => salaryComponentCalculator.AreSameMonthAndYear(leave.StartDate, payroll.PayDate)
                                                                                && salaryComponentCalculator.AreSameMonthAndYear(leave.EndDate, payroll.PayDate))
                             let salary = DecryptSalary(salaries, empLink.EmployeeId)
                             let approvedLeaves = cuurentMonthLeaves.Sum(leave => leave.StatusId == ApprovedLeaveStatus.Uid ? leave.Days : 0)
                             select new PayrollEmployeeResult(employee, empLink, approvedLeaves, salary);

            Result<PayrollEmployeeResult> result = new Result<PayrollEmployeeResult>(
                totalCount: allPayeeEmployees.Count(),
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: addDetails
            );

            return new Response<Result<PayrollEmployeeResult>>(Status.Succeeded, System.Net.HttpStatusCode.OK, result);
        }

        /// <summary>
        /// MARK: Get Payslip
        /// Asynchronously generates a payslip for the specified payroll employee link.
        /// Retrieves relevant payroll, employee, and leave data, then calculates attendance and leave information.
        /// </summary>
        /// <param name="payrollEmployeeLinkId">The unique identifier for the payroll employee link.</param>
        /// <returns>A <see cref="Response{PayslipResult}"/> containing the generated payslip result.</returns>
        public async Task<Response<PayslipResult>> GeneratePayslipAsync(Guid payrollEmployeeLinkId)
        {
            if (Guid.Empty.Equals(payrollEmployeeLinkId))
            {
                return new Response<PayslipResult>(true, HttpStatusCode.OK, Message.RequiredFieldError);
            }

            PayrollEmployeeLink payEmployee = (await _payrollEmployeeService.GetByUidAsync(payrollEmployeeLinkId)).Entity ?? new PayrollEmployeeLink();

            if (Guid.Empty.Equals(payEmployee.Uid))
            {
                return new Response<PayslipResult>(true, HttpStatusCode.OK, Message.EmployeePayrollNotExist);
            }

            // Fetching payroll user data
            Employee employee = (await _employeeService.GetByUidAsync(payEmployee.EmployeeId)).Entity ?? new Employee();
            EmployeeBankDetail bank = ((await _bankService.GetBankDetailById(employee.Uid)).Model ?? []).FirstOrDefault() ?? new EmployeeBankDetail();
            Payrolls payroll = (await GetByUidAsync(payEmployee.PayrollId)).Entity ?? new Payrolls();
            User empsUser = (await _userService.GetAllAsync()).FirstOrDefault(user => user.InfoId == employee.Uid) ?? new User();

            // Fetching school details
            Data.Entities.School school = (await _schoolService.GetByUidAsync(_callerService.TenantId)).Entity ?? new Data.Entities.School();
            school.District = (await _repository.DbContext.District.FirstOrDefaultAsync(d => d.Code!.Equals(school.District)) ?? new District()).Name;
            school.State = (await _repository.DbContext.State.FirstOrDefaultAsync(d => d.Code!.Equals(school.State)) ?? new State()).Name;

            // Fetching leave config 
            IQueryable<LeaveType> leaveTypes = await _leaveTypeService.Where(type => !type.IsDeleted && type.TenantId.Equals(_callerService.TenantId));
            LeaveType lwpType = leaveTypes.FirstOrDefault(type => type.Code!.Equals("LWP")) ?? new LeaveType();
            LeaveStatus ApprovedLeaveStatus = (await _leaveStatusService.GetAllAsync()).FirstOrDefault(o => o.Code == "APR", new LeaveStatus());

            // Fetching Leaves details
            IQueryable<LeaveApplication> allLeaves = await GetMonthsLeaves(payroll.PayDate, empsUser, ApprovedLeaveStatus);
            IQueryable<LeaveApplication> lwpLeaves = allLeaves.Where(leave => leave.LeaveTypeId.Equals(lwpType.Uid)).AsQueryable();
            int empCurrentMonthLeaves = allLeaves.Sum(leave => leave.Days);

            // Attendance calculations
            MasterBaseResult masters = (await _masterbaseservice.GetAll()).Model ?? new MasterBaseResult();
            MasterBase gender = masters.Gender!.FirstOrDefault(g => g.Code!.Equals("OTR")) ?? new MasterBase();

            int availableLeaves = leaveTypes.Where(type => type.GenderId.Equals(employee.GenderId) || type.GenderId.Equals(gender.Uid)).Sum(type => type.Count * type.Occurrence);
            int leavesTillLastMonth = (await GetLeavesTillLastMonth(payroll.PayDate, empsUser)).Count();
            int workingDays = Utility.GetMonthWorkingDays(payroll.PayDate, await GetConfigWorkingDay(_callerService.TenantId));
            int totalDays = DateTime.DaysInMonth(payroll.PayDate.Year, payroll.PayDate.Month);

            PayslipResult result = new PayslipResult(await GetPayrollComponents(payrollEmployeeLinkId), employee, bank, payroll, masters, school)
            {
                Attendance = (new { WorkingDays = workingDays, TotalDays = totalDays }),
                Leave = (new { Opening = availableLeaves - leavesTillLastMonth, Used = empCurrentMonthLeaves, Credit = 0, Encash = 0, Balance = 0, LWP = lwpLeaves.Sum(l => l.Days) })
            };

            return new Response<PayslipResult>(Status.Succeeded, HttpStatusCode.OK, result);
        }

        #endregion

        #region 'Add'

        /// <summary>
        /// Validates the payroll entry before adding it to the system. Checks for duplicate payrolls based on the pay date.
        /// </summary>
        /// <param name="model">The payroll model to be added.</param>
        public override void ValidateAdd(Payrolls model)
        {
            base.ValidateAdd(model);
            CheckForDuplicateAsync(model.PayDate);
        }

        public override async Task PreAddOperations(Payrolls entity, Payrolls model)
        {
            await GetConfigWorkingDay(_callerService.TenantId);
            await GetAllSalaryComponents();
            await base.PreAddOperations(entity, model);
        }

        /// <summary>
        /// Executes post-additional operations after a payroll entry has been successfully added. 
        /// This includes scheduling background tasks to insert employee components into the payroll.
        /// </summary>
        /// <param name="entity">The entity that was added to the database.</param>
        /// <param name="model">The model containing the data for the newly added payroll entry.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        public override async Task PostAddOperations(Payrolls entity, Payrolls model)
        {
            Guid userid = _callerService.UserUid;
            Guid tenantId = _callerService.TenantId;
            await InsertEmployeeComponentsToPayroll(entity, userid, tenantId);
        }

        #endregion

        #region 'Update'

        /// <summary>
        /// Updates an existing payroll record and recalculates the payroll components for the affected employees.
        /// This includes updating the payroll employee links and recalculating their respective components.
        /// </summary>
        /// <param name="entity">The payroll entity to be updated.</param>
        /// <param name="id">The unique identifier of the payroll to be updated.</param>
        /// <returns>A <see cref="Result{Payrolls}"/> object containing the updated payroll entity.</returns>
        public override async Task<Result<Payrolls>> UpdateAsync(Payrolls entity, Guid id)
        {
            await _repository.BeginTransaction();

            await PreCalculateOperations(entity, _callerService.UserUid, _callerService.TenantId);

            List<PayrollEmployeeLink> employees = await GetInactiveEmployeesByPayrollId(id);

            foreach (var employee in employees)
            {
                employee.Status = PayrollStatus.Created;
            }

            await PayrollsToBeCalculated(employees);

            _repository.DbContext.PayrollEmployeeLink.UpdateRange(employees);

            await _repository.CommitAsync();

            await Task.FromResult(Task.CompletedTask);

            return new Result<Payrolls>(entity);
        }

        #endregion

        #region 'Pay Employees'
        /// <summary>
        /// Takes list of employees and sets flag to paid
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        public async Task<Response<IEnumerable<PayrollEmployeeLink>>> PayEmployees(PayrollFilter filter)
        {
            if (!filter.PayrollId.HasValue)
            {
                await Task.CompletedTask;
                return new Response<IEnumerable<PayrollEmployeeLink>>(true, HttpStatusCode.OK, Message.ProvidePayroll);
            }

            IQueryable<PayrollEmployeeLink> employees = await _payrollEmployeeService.Where(employee => employee.PayrollId.Equals(filter.PayrollId)
                                                                    && employee.Status == PayrollStatus.Created);


            var paidEmployees = from employee in filter.EmployeesToBePaid
                                join payEmployee in employees on employee equals payEmployee.Uid
                                select payEmployee;

            foreach (PayrollEmployeeLink employee in paidEmployees)
            {
                employee.Status = PayrollStatus.Paid;
            }

            _repository.DbContext.PayrollEmployeeLink.UpdateRange(paidEmployees);
            await _repository.SaveAsync();

            await Task.CompletedTask;
            return new Response<IEnumerable<PayrollEmployeeLink>>(true, HttpStatusCode.OK, Message.UpdateSuccess, paidEmployees);
        }
        #endregion

        #region 'Payroll Component Calculation'

        /// <summary>
        /// Inserts the payroll components for employees into the payroll system after payroll has been generated.
        /// This includes pre-calculating and linking the necessary components for each employee's payroll.
        /// </summary>
        /// <param name="entity">The payroll entity to associate with the payroll components.</param>
        /// <param name="UserUid">The user performing the operation.</param>
        /// <param name="TenantId">The tenant ID for the operation.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        public async Task InsertEmployeeComponentsToPayroll(Payrolls entity, Guid UserUid, Guid TenantId)
        {
            await _repository.BeginTransaction();

            await PreCalculateOperations(entity, UserUid, TenantId);

            var employeeEntities = await EmployeesToBeAdded(entity);

            await PayrollsToBeCalculated(employeeEntities);

            await _repository.DbContext.PayrollEmployeeLink.AddRangeAsync(employeeEntities);

            await _repository.CommitAsync();

            await Task.FromResult(Task.CompletedTask);
        }

        /// <summary>
        /// Retrieves the employees that need to be added to a specific payroll entity. 
        /// For each employee, their salary is decrypted and linked to the payroll.
        /// </summary>
        /// <param name="entity">The payroll entity to associate the employees with.</param>
        /// <returns>An <see cref="IQueryable{PayrollEmployeeLink}"/> collection of payroll employee links to be added.</returns>
        public async Task<IQueryable<PayrollEmployeeLink>> EmployeesToBeAdded(Payrolls entity)
        {
            IQueryable<Employee> employees = await GetAllEmployees();

            var entities = new List<PayrollEmployeeLink>();

            foreach (var employee in employees)
            {
                decimal? salary = this.salaryComponentCalculator.DecryptSalary(employee.Uid);
                var payrollEmployeeLink = await ToPayrollEmployeeServiceLink(entity, employee, salary);
                entities.Add(payrollEmployeeLink);
            }

            await Task.FromResult(Task.CompletedTask);
            return entities.AsQueryable<PayrollEmployeeLink>();
        }

        /// <summary>
        /// Calculates and adds the payroll components for each employee linked to a payroll. 
        /// This function partitions the components by type and calculates them based on the employee's salary and components.
        /// </summary>
        /// <param name="entities">The collection of payroll employee links for which the payroll components will be calculated.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        public async Task PayrollsToBeCalculated(IEnumerable<PayrollEmployeeLink> entities)
        {
            salaryComponentCalculator.PartitionComponentsByType();

            var components = await salaryComponentCalculator.CalculatePayrolls(entities);

            if (!components.Any())
            {
                await Task.CompletedTask;
                return;
            }

            await _repository.DbContext.PayrollComponentLink.AddRangeAsync(components);

            await Task.FromResult(Task.CompletedTask);
        }

        #endregion

        #region 'Getter Functions'

        /// <summary>
        /// Retrieves all employees from the system for use in payroll calculations.
        /// </summary>
        /// <returns>An <see cref="IQueryable{Employee}"/> collection of all employees in the system.</returns>
        public async Task<IQueryable<Employee>> GetAllEmployees()
        {
            return await _employeeService.Where(e => !e.IsDeleted && (e.TenantId.Equals(salaryComponentCalculator.TenantId) || e.TenantId.Equals(_callerService.TenantId)));
        }

        /// <summary>
        /// Retrieves all salary components from the system to be used in payroll calculations.
        /// </summary>
        /// <returns>A list of all <see cref="SalaryComponents"/> in the system.</returns>
        public async Task<List<SalaryComponents>> GetAllSalaryComponents()
        {
            List<SalaryComponents> components = (await _salaryComponentService.Where(e => !e.IsDeleted
                                                         && (e.TenantId.Equals(salaryComponentCalculator.TenantId)
                                                         || e.TenantId.Equals(_callerService.TenantId)
                                                         || e.Code.Equals("GROSS")))).ToList();

            if (components.Count <= 1) throw new ValidationException(Message.NoCompFound);

            return components;
        }

        /// <summary>
        /// Retrieves all salary records from the system for use in payroll calculations.
        /// </summary>
        /// <returns>An <see cref="IQueryable{Salary}"/> collection of all salaries in the system.</returns>
        public async Task<IQueryable<Salary>> GetAllSalaries()
        {
            return await _salaryService.Where(e => !e.IsDeleted && (e.TenantId.Equals(salaryComponentCalculator.TenantId) || e.TenantId.Equals(_callerService.TenantId)));
        }

        public async Task<List<int>> GetConfigWorkingDay(Guid tenantId)
        {
            PayConfig workdays = (await _payConfigService.GetAllAsync()).FirstOrDefault(config => config.TenantId.Equals(tenantId) && config.Code!.Equals("WRKDY")) ?? throw new ValidationException(Message.WorkdayNotAvl);
            if (String.IsNullOrEmpty(workdays.Value))
            {
                throw new ValidationException(Message.WorkdayNotAvl);
            }
            return workdays.Value.Split(',').Select(day => int.Parse(day)).ToList();
        }

        public async Task<List<PayrollComponentLink>> GetPayrollComponents(Guid payrollEmployeeLinkId)
        {
            return (await _payrollComponentService.GetAllAsync()).Where(comp => comp.PayrollEmployeeLinkId.Equals(payrollEmployeeLinkId)).ToList();
        }

        #endregion

        #region 'Private Functions'

        /// <summary>
        /// Retrieves a list of inactive employees associated with a specific payroll ID. 
        /// Inactive employees are those who are not yet linked or have a status marked as false.
        /// </summary>
        /// <param name="id">The payroll ID to filter inactive employees by.</param>
        /// <returns>A list of <see cref="PayrollEmployeeLink"/> entities representing the inactive employees for the specified payroll ID.</returns>
        public async Task<List<PayrollEmployeeLink>> GetInactiveEmployeesByPayrollId(Guid id)
        {
            var employees = (await _payrollEmployeeService.GetAllAsync()).ToList().Where(employee => employee.PayrollId.Equals(id) && employee.Status == PayrollStatus.Pending);

            return (from employee in employees
                    join salary in salaryComponentCalculator.salaries on employee.EmployeeId equals salary.EmployeeId
                    select employee).ToList();
        }

        /// <summary>
        /// Retrieves the user ID associated with a given employee ID.
        /// This is used for linking leave applications to payrolls.
        /// </summary>
        /// <param name="users">The list of users to search from.</param>
        /// <param name="employeeId">The employee ID to look up.</param>
        /// <returns>The <see cref="Guid"/> representing the user ID associated with the employee.</returns>
        public static Guid GetUserId(IQueryable<User> users, Guid employeeId)
        {
            User user = users.FirstOrDefault(user => user.InfoId == employeeId) ?? new User();
            return user.Uid;
        }

        /// <summary>
        /// Decrypts the salary information for a given employee.
        /// If the salary is found, it is decrypted and returned as a decimal. If no salary is found, it returns zero.
        /// </summary>
        /// <param name="salaries">The collection of salary records.</param>
        /// <param name="employeeId">The employee ID to look up.</param>
        /// <returns>A decimal representing the decrypted salary for the specified employee.</returns>
        public static decimal DecryptSalary(IQueryable<Salary> salaries, Guid employeeId)
        {
            Salary empSalary = salaries
                                  .Where(salary => !salary.IsDeleted)
                                  .FirstOrDefault(salary => salary.EmployeeId == employeeId)
                                ?? new Salary();
            if (string.IsNullOrEmpty(empSalary.Gross)) return 0;
            return Int32.Parse(Security.Decrypt(empSalary.Gross));
        }

        /// Validation for duplicate name
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        private void CheckForDuplicateAsync(DateTime date)
        {
            Payrolls? payrolls = _repository.DbContext.Payrolls.Where(p => !p.IsDeleted && p.PayDate.Month.Equals(date.Month) && p.PayDate.Year.Equals(date.Year) && p.TenantId.Equals(_callerService.TenantId)).FirstOrDefault();
            if (payrolls != null)
            {
                throw new ValidationException(Message.PayrollAlreadyGenerated);
            }
        }

        /// <summary>
        /// Creates a new payroll employee link between a payroll and an employee.
        /// </summary>
        /// <param name="entity">The payroll entity.</param>
        /// <param name="employee">The employee to link to the payroll.</param>
        /// <param name="UserUid">The user performing the operation.</param>
        /// <param name="TenantId">The tenant ID for the operation.</param>
        /// <returns>A PayrollEmployeeLink representing the link between payroll and employee.</returns>
        public async Task<PayrollEmployeeLink> ToPayrollEmployeeServiceLink(Payrolls entity, Employee employee, decimal? salary)
        {
            await Task.CompletedTask;
            return new PayrollEmployeeLink(entity, employee)
            {
                Status = salary.HasValue ? PayrollStatus.Created : PayrollStatus.Pending,
                Uid = Guid.NewGuid(),
                CreatedBy = salaryComponentCalculator.UserUid,
                UpdatedBy = salaryComponentCalculator.UserUid,
                TenantId = salaryComponentCalculator.TenantId,
                IsActive = true,
                DeletedOn = null
            };
        }

        /// <summary>
        /// Retrieves a list of payroll records for the current user, filtered by the provided filter parameters.
        /// </summary>
        /// <param name="filter">The filter criteria to be applied to the payroll records.</param>
        /// <returns>A <see cref="Response{Result{PayrollVm}}"/> containing the filtered list of payrolls and pagination information.</returns>
        public async Task<Response<Result<PayrollVm>>> GetMyPayrolls(PayrollFilter filter)
        {
            User user = (await _userService.GetByUidAsync(_callerService.UserUid)).Entity ?? new User();
            IQueryable<Payrolls> payrolls = await GetAll();
            IQueryable<PayrollEmployeeLink> payEmployees = await _payrollEmployeeService.Where(emp => emp.EmployeeId.Equals(user.InfoId));
            IEnumerable<PayrollVm> query = from payroll in payrolls
                                           join employee in payEmployees on payroll.Uid equals employee.PayrollId
                                           where employee.Status == PayrollStatus.Paid
                                           select new PayrollVm(payroll, employee);

            Result<PayrollVm> result = new Result<PayrollVm>(totalCount: query.Count(),
                                                             pageSize: filter.PageSize,
                                                             pageNum: filter.Page,
                                                             results: query);

            return new Response<Result<PayrollVm>>(true, HttpStatusCode.OK, result);
        }

        /// <summary>
        /// Asynchronously retrieves the leave applications for a specified employee for the given month.
        /// Optionally filters by leave status if provided.
        /// </summary>
        /// <param name="date">The date representing the month for which the leaves are being queried.</param>
        /// <param name="employee">The user object representing the employee whose leaves are being queried.</param>
        /// <param name="status">An optional leave status filter (e.g., "Approved").</param>
        /// <returns>An <see cref="IQueryable{LeaveApplication}"/> containing the leave applications for the specified employee and month.</returns>
        public async Task<IQueryable<LeaveApplication>> GetMonthsLeaves(DateTime date, User employee, LeaveStatus? status)
        {
            IQueryable<LeaveApplication> quary = (await _leaveApplicationService.GetAllAsync()).Where(leave =>
                                                                   leave.UserId == employee.Uid
                                                                && salaryComponentCalculator.AreSameMonthAndYear(leave.StartDate, date)
                                                                && salaryComponentCalculator.AreSameMonthAndYear(leave.EndDate, date)).AsQueryable();
            if (status != null)
            {
                quary = quary.Where(leave => leave.StatusId == status.Uid);
            }
            return quary;
        }

        public async Task<IQueryable<LeaveApplication>> GetLeavesTillLastMonth(DateTime date, User employee)
        {
            DateTime startOfYear = new DateTime(date.Year, 1, 1);
            DateTime firstDayOfPreviousMonth = new DateTime(date.Year, date.Month, 1).AddMonths(-1);
            DateTime lastDayOfPreviousMonth = firstDayOfPreviousMonth.AddMonths(1).AddDays(-1);

            IQueryable<LeaveApplication> quary = (await _leaveApplicationService.GetAllAsync()).Where(leave =>
                                                                   leave.UserId == employee.Uid
                                                                && leave.StartDate >= startOfYear && leave.EndDate <= lastDayOfPreviousMonth).AsQueryable();
            return quary;
        }

        #endregion

        #region 'Setting Pre Calculation Enviornment'
        /// <summary>
        /// Prepares the necessary data (salaries and salary components) for payroll calculations.
        /// </summary>
        /// <returns>A Task representing the asynchronous preparation operation.</returns>
        public async Task PreCalculateOperations(Payrolls payroll, Guid UserUid, Guid TenantId)
        {
            this.salaryComponentCalculator.UseCallerConfigurations(UserUid, TenantId);

            LeaveType lwpType = (await _leaveTypeService.GetAllAsync()).FirstOrDefault(type => type.Code!.Equals("LWP")) ?? new LeaveType();
            Guid ApprovedLeaveStatusId = (await _leaveStatusService.GetAllAsync()).FirstOrDefault(o => o.Code == "APR", new LeaveStatus()).Uid;

            salaryComponentCalculator.salaries = await GetAllSalaries();
            salaryComponentCalculator.salaryComponents = await GetAllSalaryComponents();
            salaryComponentCalculator.users = (await _userService.GetAllAsync()).AsQueryable();
            salaryComponentCalculator.payroll = payroll;
            salaryComponentCalculator.holidays = (await _holidayService.GetAllAsync()).Where(holiday => salaryComponentCalculator.AreSameMonthAndYear(holiday.Date, payroll.PayDate)).AsQueryable();
            salaryComponentCalculator.leaves = (await _leaveApplicationService.GetAllAsync()).Where(leave => leave.LeaveTypeId.Equals(lwpType.Uid)).AsQueryable();
            salaryComponentCalculator.UseConfigurations(ApprovedLeaveStatusId, await GetConfigWorkingDay(TenantId));

            await Task.FromResult(Task.CompletedTask);
        }



        #endregion
    }
}