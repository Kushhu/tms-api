// <copyright file="PageSeed.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2025 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>09-04-2025</date>
// <summary>PageSeed class </summary>

using School.Data.Constants;
using School.Data.Entities;
using School.Data.Helpers;
using School.DB.Context;

namespace School.DB.Seeds
{
    public class PageSeed : BaseSeed
    {
        public PageSeed(TenantContext context)
            : base(context)
        {

        }
        public override void Init()
        {
            IList<Page> pages = new List<Page>();

            if (context.Page.Count() == 0)
            {
                pages.Add(new Page()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Dashboard",
                    Label = "Dashboard",
                    Icon = "house",
                    Url = "dashboard",
                    Code = PageCode.Dashboard,
                    Sort = 1,
                    IsDefault = true,
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                pages.Add(new Page()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Class",
                    Label = "Class",
                    Icon = "Class",
                    Url = "class",
                    Code = PageCode.Class,
                    Sort = 2,
                    IsDefault = false,
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                pages.Add(new Page()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Employee",
                    Label = "Employee",
                    Icon = "Employee",
                    Url = "employee",
                    Code = PageCode.Employee,
                    Sort = 3,
                    IsDefault = false,
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                pages.Add(new Page()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Assessment",
                    Label = "Exam",
                    Icon = "righ",
                    Url = "assessment",
                    Code = PageCode.Exam,
                    Sort = 6,
                    IsDefault = false,
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                
                pages.Add(new Page()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Class Student Report",
                    Label = "Class Student",
                    Icon = "",
                    Url = "report/class-student-report",
                    Code = PageCode.ClassStudentReport,
                    Sort = 11,
                    IsDefault = false,
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                pages.Add(new Page()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Division",
                    Label = "Division",
                    Icon = "",
                    Url = "master/division",
                    Code = PageCode.Division,
                    Sort = 23,
                    IsDefault = false,
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                
                pages.Add(new Page()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Fee Component",
                    Label = "Fee Component",
                    Icon = "",
                    Url = "master/fee-component",
                    Code = PageCode.FeeComponent,
                    Sort = 8,
                    IsDefault = false,
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                pages.Add(new Page()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Fees Collection Report",
                    Label = "Fees Collection",
                    Icon = "",
                    Url = "report/fees-collection",
                    Code = PageCode.FeeCollectionReport,
                    Sort = 15,
                    IsDefault = false,
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                pages.Add(new Page()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Holidays",
                    Label = "Holidays",
                    Icon = "calendar",
                    Url = "public-holiday",
                    Code = PageCode.Holidays,
                    Sort = 31,
                    IsDefault = false,
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                pages.Add(new Page()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Leave Request",
                    Label = "Leave Request",
                    Icon = "",
                    Url = "leave/leave-requests",
                    Code = PageCode.LeaveRequest,
                    Sort = 16,
                    IsDefault = false,
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                pages.Add(new Page()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Leave Type",
                    Label = "Leave Type",
                    Icon = "leave",
                    Url = "leave-type",
                    Code = PageCode.LeaveType,
                    Sort = 17,
                    IsDefault = false,
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                pages.Add(new Page()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Medium",
                    Label = "Medium",
                    Icon = "",
                    Url = "master/medium",
                    Code = PageCode.Medium,
                    Sort = 26,
                    IsDefault = false,
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                pages.Add(new Page()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "My Payroll",
                    Label = "My Payroll",
                    Icon = "money",
                    Url = "payroll/mypayroll",
                    Code = PageCode.MyPayroll,
                    Sort = 1,
                    IsDefault = false,
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                pages.Add(new Page()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Notification List",
                    Label = "Notification List",
                    Icon = "",
                    Url = "settings/notification-settings",
                    Code = PageCode.NotificationList,
                    Sort = 35,
                    IsDefault = false,
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                pages.Add(new Page()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Notification Type",
                    Label = "Notification Type",
                    Icon = "",
                    Url = "master/notification",
                    Code = PageCode.NotificationType,
                    Sort = 34,
                    IsDefault = false,
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                pages.Add(new Page()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Payroll",
                    Label = "Staff Payroll",
                    Icon = "money",
                    Url = "payroll",
                    Code = PageCode.payroll,
                    Sort = 18,
                    IsDefault = false,
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                pages.Add(new Page()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Policy",
                    Label = "Policy",
                    Icon = "note",
                    Url = "Policy",
                    Code = PageCode.Policy,
                    Sort = 30,
                    IsDefault = false,
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                pages.Add(new Page()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Section",
                    Label = "Section",
                    Icon = "",
                    Url = "master/section",
                    Code = PageCode.Section,
                    Sort = 28,
                    IsDefault = false,
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                pages.Add(new Page()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Session",
                    Label = "Session",
                    Icon = "calendar",
                    Url = "session",
                    Code = PageCode.Session,
                    Sort = 5,
                    IsDefault = false,
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                pages.Add(new Page()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Shift",
                    Label = "Shift",
                    Icon = "",
                    Url = "master/shift",
                    Code = PageCode.Shift,
                    Sort = 29,
                    IsDefault = false,
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                pages.Add(new Page()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Student",
                    Label = "Student",
                    Icon = "student",
                    Url = "student",
                    Code = PageCode.Student,
                    Sort = 4,
                    IsDefault = false,
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                pages.Add(new Page()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Student Attendance Report",
                    Label = "Student Attendance",
                    Icon = "",
                    Url = "report/student-attendance-report",
                    Code = PageCode.StudentAttendanceReport,
                    Sort = 12,
                    IsDefault = false,
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                pages.Add(new Page()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Student Exam",
                    Label = "Student Exam",
                    Icon = "check-done-01",
                    Url = "student-exam",
                    Code = PageCode.StudentExam,
                    Sort = 2,
                    IsDefault = false,
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                pages.Add(new Page()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Student Fee",
                    Label = "Student Fee",
                    Icon = "sd sd-wallet-02",
                    Url = PageCode.StudentFee,
                    Code = "STF",
                    Sort = 5,
                    IsDefault = false,
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                pages.Add(new Page()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Student Fees Collection",
                    Label = "Student Fees Collection",
                    Icon = "monyes",
                    Url = "master/student-fee",
                    Code = PageCode.StudentFeeCollection,
                    Sort = 7,
                    IsDefault = false,
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                pages.Add(new Page()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Student Fees Report",
                    Label = "Student Fees Report",
                    Icon = "",
                    Url = "report/student-fees-report",
                    Code = PageCode.StudentFeeReport,
                    Sort = 13,
                    IsDefault = false,
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                pages.Add(new Page()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Student Session",
                    Label = "Student Session",
                    Icon = "calendar-plus-02",
                    Url = "student-session",
                    Code = PageCode.StudentSession,
                    Sort = 3,
                    IsDefault = false,
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                pages.Add(new Page()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Subjects",
                    Label = "Subjects",
                    Icon = "",
                    Url = "master/subject",
                    Code = PageCode.Subjects,
                    Sort = 22,
                    IsDefault = false,
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                pages.Add(new Page()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Visitor Book",
                    Label = "Visitor Book",
                    Icon = "book",
                    Url = "visitor-book",
                    Code = PageCode.VisistorBook,
                    Sort = 21,
                    IsDefault = false,
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                pages.Add(new Page()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Announcement",
                    Label = "Announcement",
                    Icon = "speaker",
                    Url = "announcement",
                    Code = PageCode.Announcement,
                    Sort = 20,
                    IsDefault = false,
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                pages.Add(new Page()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Attendance",
                    Label = "Attendance",
                    Icon = "sd sd-file-06",
                    Url = "student-attendance",
                    Code = PageCode.Attendance,
                    Sort = 4,
                    IsDefault = false,
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                pages.Add(new Page()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Board",
                    Label = "Board",
                    Icon = "",
                    Url = "master/board",
                    Code = PageCode.Board,
                    Sort = 27,
                    IsDefault = false,
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                pages.Add(new Page()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Class Attendacne Report",
                    Label = "Class Attendacne Report",
                    Icon = "",
                    Url = "report/class-attendance-report",
                    Code = PageCode.ClassAttendanceReport,
                    Sort = 9,
                    IsDefault = false,
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                pages.Add(new Page()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Class Fees Report",
                    Label = "Class Fees Report",
                    Icon = "",
                    Url = "report/class-fees-report",
                    Code = PageCode.ClassFeesReport,
                    Sort = 10,
                    IsDefault = false,
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                pages.Add(new Page()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Education Year",
                    Label = "Education Year",
                    Icon = "",
                    Url = "master/education-year",
                    Code = PageCode.EducationYear,
                    Sort = 24,
                    IsDefault = false,
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                pages.Add(new Page()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Payroll Setting",
                    Label = "Payroll Setting",
                    Icon = "setting",
                    Url = "payroll/settings",
                    Code = PageCode.PayrollSettings,
                    Sort = 19,
                    IsDefault = false,
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                pages.Add(new Page()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Stream",
                    Label = "Stream",
                    Icon = "",
                    Url = "master/stream",
                    Code = PageCode.Stream,
                    Sort = 25,
                    IsDefault = false,
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                pages.Add(new Page()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Student Exam Report",
                    Label = "Student Exam",
                    Icon = "",
                    Url = "report/student-exam-report",
                    Code = PageCode.StudentExamReport,
                    Sort = 14,
                    IsDefault = false,
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                pages.Add(new Page()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Student Promotion",
                    Label = "Student Promotion",
                    Icon = "user",
                    Url = "student-promotion",
                    Code = PageCode.StudentPromotion,
                    Sort = 33,
                    IsDefault = false,
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                pages.Add(new Page()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Users",
                    Label = "Users",
                    Icon = "profile",
                    Url = "user",
                    Code = PageCode.Users,
                    Sort = 32,
                    IsDefault = false,
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });
                pages.Add(new Page()
                { 
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Inquiry",
                    Label = "Inquiry",
                    Icon = "",
                    Url = "inquiry",
                    Code = PageCode.Inquiry,
                    Sort = 5,
                    IsDefault = false,
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true
                });
                pages.Add(new Page()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Leave Dashboard",
                    Label = "Leave Dashboard",
                    Icon = "",
                    Url = "leave/dashboard",
                    Code = PageCode.LeaveDashboard,
                    Sort = 1,
                    IsDefault = false,
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true
                });
                pages.Add(new Page()
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "My leaves",
                    Label = "My leaves",
                    Icon = "",
                    Url = "leave",
                    Code = PageCode.MyLeave,
                    Sort = 2,
                    IsDefault = false,
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true
                });

                context.Page.AddRange(pages);
                context.SaveChanges();
            }
        }
    }
}
