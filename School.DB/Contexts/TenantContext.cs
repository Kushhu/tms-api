using Microsoft.EntityFrameworkCore;
using School.Data.Entities;
using School.Data.Models;

namespace School.DB.Context
{
    public class TenantContext : DbContext
    {
        private readonly IAppConfig? _appConfig;

        public TenantContext()
        {

        }

        public TenantContext(IAppConfig appConfig)
        {
            _appConfig = appConfig;
            Database.SetCommandTimeout(150000);
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(_appConfig!.TenantConnectionString);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
        }

        public DbSet<ErrorLog> ErrorLog { get; set; }

        public DbSet<Data.Entities.School> School { get; set; }

        public DbSet<User> User { get; set; }
        public DbSet<UserDetail> UserDetail { get; set; }

        public DbSet<Role> Role { get; set; }

        public DbSet<UserRole> UserRole { get; set; }

        public DbSet<Token> Token { get; set; }

        public DbSet<RefreshToken> RefreshToken { get; set; }

        public DbSet<Location> Location { get; set; }

        public DbSet<EducationYear> EducationYear { get; set; }

        public DbSet<FeeComponent> FeeComponent { get; set; }

        public DbSet<Subject> Subject { get; set; }

        public DbSet<SelectOption> SelectOption { get; set; }

        public DbSet<Employee> Employee { get; set; }

        public DbSet<Shift> Shift { get; set; }

        public DbSet<EmployeeEducation> EmployeeEducation { get; set; }

        public DbSet<EmployeeBankDetail> EmployeeBankDetail { get; set; }

        public DbSet<EmployeeExperience> EmployeeExperience { get; set; }

        public DbSet<EmployeeIdentity> EmployeeIdentity { get; set; }

        public DbSet<Student> Student { get; set; }

        public DbSet<StudentEducation> StudentEducation { get; set; }

        public DbSet<StudentGuardian> StudentGuardian { get; set; }

        public DbSet<Class> Class { get; set; }

        public DbSet<ClassFee> ClassFee { get; set; }

        public DbSet<ClassFeeStructure> ClassFeeStructure { get; set; }

        public DbSet<ClassFeeStructureHistory> ClassFeeStructureHistory { get; set; }

        public DbSet<ClassSession> ClassSession { get; set; }

        public DbSet<ClassSessionDayLink> ClassSessionDayLink { get; set; }

        public DbSet<ClassStudentLink> ClassStudentLink { get; set; }

        public DbSet<ClassStudentLinkHistory> ClassStudentLinkHistory { get; set; }

        public DbSet<ClassSubject> ClassSubject { get; set; }

        public DbSet<ClassSubjectTeacherLink> ClassSubjectTeacherLink { get; set; }

        public DbSet<EmployeeEmergencyContact> EmployeeEmergencyContact { get; set; }

        public DbSet<EmployeeFamilyInfo> EmployeeFamilyInfo { get; set; }

        public DbSet<SessionAttendance> SessionAttendance { get; set; }

        public DbSet<StudentFee> StudentFee { get; set; }

        public DbSet<Streams> Streams { get; set; }

        public DbSet<Medium> Medium { get; set; }

        public DbSet<StudentPreviousSchool> StudentPreviousSchool { get; set; }

        public DbSet<StudentDocument> StudentDocument { get; set; }

        public DbSet<StudentDisability> StudentDisability { get; set; }

        public DbSet<Themes> Themes { get; set; }

        public DbSet<ThemeComponent> ThemeComponent { get; set; }

        public DbSet<ThemeComponentLink> ThemeComponentLink { get; set; }

        public DbSet<City> City { get; set; }

        public DbSet<MasterClass> MasterClass { get; set; }

        public DbSet<State> State { get; set; }

        public DbSet<BloodGroup> BloodGroup { get; set; }

        public DbSet<Religion> Religion { get; set; }

        public DbSet<Cast> Cast { get; set; }

        public DbSet<Category> Category { get; set; }

        public DbSet<Country> Country { get; set; }

        public DbSet<District> District { get; set; }

        public DbSet<Village> Village { get; set; }

        public DbSet<FeeMode> FeeMode { get; set; }

        public DbSet<FeeType> FeeType { get; set; }

        public DbSet<Gender> Gender { get; set; }

        public DbSet<JobType> JobType { get; set; }

        public DbSet<Degree> Degree { get; set; }

        public DbSet<Relation> Relation { get; set; }

        public DbSet<AccountType> AccountType { get; set; }

        public DbSet<Assessment> Assessment { get; set; }

        public DbSet<AssessmentSubjectLink> AssessmentSubjectLink { get; set; }

        public DbSet<Division> Division { get; set; }

        public DbSet<Section> Section { get; set; }

        public DbSet<ClassStudent> ClassStudent { get; set; }

        public DbSet<ClassShift> ClassShift { get; set; }

        public DbSet<ClassShiftLink> ClassShiftLink { get; set; }

        public DbSet<Board> Board { get; set; }

        public DbSet<LeaveType> LeaveType { get; set; }

        public DbSet<LeaveStatus> LeaveStatus { get; set; }

        public DbSet<LeaveDuration> LeaveDuration { get; set; }

        public DbSet<LeaveTimeSlot> LeaveTimeSlot { get; set; }

        public DbSet<LeaveApplication> LeaveApplication { get; set; }

        public DbSet<LeaveApplicationLink> LeaveApplicationLink { get; set; }

        public DbSet<Policies> Policies { get; set; }

        public DbSet<PublicHolidays> PublicHolidays { get; set; }

        public DbSet<AssessmentResultLink> AssessmentResultLink { get; set; }

        public DbSet<Announcement> Announcement { get; set; }

        public DbSet<StudentFamilyInfo> StudentFamilyInfo { get; set; }

        public DbSet<EmployeeDisability> EmployeeDisability { get; set; }

        public DbSet<Designation> Designation { get; set; }

        public DbSet<MailConfigs> MailConfigs { get; set; }

        public DbSet<EmployeeAttendance> EmployeeAttendance { get; set; }

        public DbSet<Menu> Menus { get; set; }

        public DbSet<MenuItem> MenuItems { get; set; }

        public DbSet<SalaryComponents> SalaryComponents { get; set; }

        public DbSet<Salary> Salary { get; set; }

        public DbSet<SalaryHistory> SalaryHistory { get; set; }

        public DbSet<TaxSlabs> TaxSlabs { get; set; }

        public DbSet<Payrolls> Payrolls { get; set; }

        public DbSet<PayrollComponentLink> PayrollComponentLink { get; set; }

        public DbSet<PayConfig> PayConfig { get; set; }

        public DbSet<FinancialYear> FinancialYear { get; set; }

        public DbSet<PayrollEmployeeLink> PayrollEmployeeLink { get; set; }

        public DbSet<Brand> Brand { get; set; }

        public DbSet<ProductCategory> ProductCategory { get; set; }

        public DbSet<Product> Product { get; set; }

        public DbSet<MenuComponent> MenuComponets { get; set; }

        public DbSet<MenuItemComponentLink> MenuItemComponentLinks { get; set; }

        public DbSet<RoleMenuPermissionLink> RoleMenuPermissionLink { get; set; }

        public DbSet<RoleMenuComponentPermissionLink> RoleMenuComponentPermissionLink { get; set; }

        public DbSet<ResignationApplication> ResignationApplication { get; set; }

        public DbSet<ResultType> ResultType { get; set; }

        public DbSet<VisitorBook> VisitorBook {  get; set; }
        public DbSet<UserDeviceTokens> UserDeviceTokens {  get; set; }
        public DbSet<NotificationConfig> NotificationConfig {  get; set; }
        public DbSet<NotificationConfigLink> NotificationConfigLink {  get; set; }
        public DbSet<Notifications> Notifications {  get; set; }
        public DbSet<NotificationConfigRoleLink> NotificationConfigRoleLink { get; set; }

        public DbSet<SchoolBiometric> SchoolBiometric { get; set; }

        public DbSet<StudentAttendance> StudentAttendance { get; set; }
        public DbSet<SmsConfigTemplateLink> SmsConfigTemplateLinks { get; set; }
        public DbSet<TenantSmsConfig> TenantSmsConfigs { get; set; }
        public DbSet<IdCardTemplate> IdCardTemplate { get; set; }
        public DbSet<IdCardTemplateLink> IdCardTemplateLink { get; set; }
        public DbSet<Inquiry> Inquiry { get; set; }
        public DbSet<ExamGrade> ExamGrade { get; set; }
        public DbSet<ExamType> ExamType { get; set; }
        public DbSet<SchoolSettings> SchoolSettings { get; set; }

        public DbSet<ProxyClassTeacher> ProxyClassTeacher { get; set; }
        public DbSet<Page> Page { get; set; }
        public DbSet<Data.Entities.Action> Action { get; set; }
        public DbSet<PageComponent> PageComponent { get; set; }
        public DbSet<PageActionLink> PageActionLink { get; set; }
        public DbSet<PageComponentLink> PageComponentLink { get; set; }
        public DbSet<MenuTemplates> MenuTemplates { get; set; }
        public DbSet<MenuTemplatePageLink> MenuTemplatePageLink { get; set; }
        public DbSet<MenuTemplateComponentPermission> MenuTemplateComponentPermission { get; set; }
        public DbSet<MenuTemplateActionPermission> MenuTemplateActionPermission { get; set; }
    }
}