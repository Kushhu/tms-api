using School.Data.Constants;
using School.Data.Entities;
using School.Data.Helpers;
using School.DB.Context;

namespace School.DB.Seeds
{
    public class PageComponentLinkSeed : BaseSeed
    {
        public PageComponentLinkSeed(TenantContext context) : base(context)
        {
        }

        public override void Init()
        {
            IList<PageComponentLink> pageComponentLinks = [];

            if(context.PageComponentLink.Count() == 0)
            {
                Dictionary<string, Page> pages = context.Page.Where(p => !p.IsDeleted).ToDictionary(p => p.Code!, p => p);
                Dictionary<string, PageComponent> pageComponents = context.PageComponent.Where(p => !p.IsDeleted).ToDictionary(p => p.Code!, p => p);

                Dictionary<string, List<string>> pageComponentsMappings = GetSeedsData();

                foreach (var mapping in pageComponentsMappings)
                {
                    if (!pages.TryGetValue(mapping.Key, out Page? page))
                    {
                        continue;
                    }

                    foreach (var componentCode in mapping.Value)
                    {
                        if (!pageComponents.TryGetValue(componentCode, out PageComponent? component))
                        {
                            continue;
                        }

                        pageComponentLinks.Add(CreatePageComponentLink(page.Uid, component.Uid));
                    }
                }

                context.PageComponentLink.AddRange(pageComponentLinks);
                context.SaveChanges();
            }
        }

        private PageComponentLink CreatePageComponentLink(Guid pageId, Guid componentId)
        {
            return new PageComponentLink
            {
                Uid = new Guid(Guid.NewGuid().ToString()),
                PageId = pageId,
                PageComponentId = componentId,
                CreatedOn = Utility.GetCurrentDateTime(),
                IsDeleted = false,
                IsActive = true
            };
        }

        private Dictionary<string, List<string>> GetSeedsData()
        {
            return new Dictionary<string, List<string>>
            {
                {
                    PageCode.Class,
                    new List<string>
                    {
                        PageComponentsCode.Fee, PageComponentsCode.List, PageComponentsCode.Overview, PageComponentsCode.Session, PageComponentsCode.Shifts, PageComponentsCode.Student, PageComponentsCode.Subjects
                    }
                },
                {
                    PageCode.ClassStudentReport,
                    new List<string>
                    {
                        PageComponentsCode.List
                    }
                },
                {
                    PageCode.Dashboard,
                    new List<string>
                    {
                        PageComponentsCode.List
                    }
                },
                {
                    PageCode.Division,
                    new List<string>
                    {
                        PageComponentsCode.List, PageComponentsCode.Overview
                    }
                },
                {
                    PageCode.Employee,
                    new List<string>
                    {
                        PageComponentsCode.List, PageComponentsCode.Overview, PageComponentsCode.Disablity, PageComponentsCode.Document, PageComponentsCode.EducationHistory, PageComponentsCode.Experiance, PageComponentsCode.Guardian, PageComponentsCode.Salary
                    }
                },
                {
                    PageCode.FeeComponent,
                    new List<string>
                    {
                        PageComponentsCode.List, PageComponentsCode.Overview
                    }
                },
                {
                    PageCode.FeeCollectionReport,
                    new List<string>
                    {
                        PageComponentsCode.List
                    }
                },
                {
                    PageCode.Holidays,
                    new List<string>
                    {
                        PageComponentsCode.List, PageComponentsCode.Overview
                    }
                },
                {
                    PageCode.Inquiry,
                    new List<string>
                    {
                        PageComponentsCode.List, PageComponentsCode.Overview
                    }
                },
                {
                    PageCode.LeaveDashboard,
                    new List<string>
                    {
                        PageComponentsCode.List
                    }
                },
                {
                    PageCode.LeaveRequest,
                    new List<string>
                    {
                        PageComponentsCode.List
                    }
                },
                {
                    PageCode.LeaveType,
                    new List<string>
                    {
                        PageComponentsCode.List, PageComponentsCode.Overview
                    }
                },
                {
                    PageCode.Medium,
                    new List<string>
                    {
                        PageComponentsCode.List, PageComponentsCode.Overview
                    }
                },
                {
                    PageCode.MyLeave,
                    new List<string>
                    {
                        PageComponentsCode.List, PageComponentsCode.Overview
                    }
                },
                {
                    PageCode.MyPayroll,
                    new List<string>
                    {
                        PageComponentsCode.List, PageComponentsCode.Overview
                    }
                },
                {
                    PageCode.NotificationList,
                    new List<string>
                    {
                        PageComponentsCode.List
                    }
                },
                {
                    PageCode.NotificationType,
                    new List<string>
                    {
                        PageComponentsCode.List, PageComponentsCode.Overview
                    }
                },
                {
                    PageCode.payroll,
                    new List<string>
                    {
                        PageComponentsCode.List, PageComponentsCode.Overview
                    }
                },
                {
                    PageCode.Policy,
                    new List<string>
                    {
                        PageComponentsCode.List, PageComponentsCode.Overview
                    }
                },
                {
                    PageCode.Section,
                    new List<string>
                    {
                        PageComponentsCode.List, PageComponentsCode.Overview
                    }
                },
                {
                    PageCode.Session,
                    new List<string>
                    {
                        PageComponentsCode.List, PageComponentsCode.Attendance
                    }
                },
                {
                    PageCode.Shift,
                    new List<string>
                    {
                        PageComponentsCode.List, PageComponentsCode.Overview
                    }
                },
                {
                    PageCode.Student,
                    new List<string>
                    {
                        PageComponentsCode.List, PageComponentsCode.Overview
                    }
                },
                {
                    PageCode.StudentAttendanceReport,
                    new List<string>
                    {
                        PageComponentsCode.List
                    }
                },
                {
                    PageCode.StudentExam,
                    new List<string>
                    {
                        PageComponentsCode.List
                    }
                },
                {
                    PageCode.StudentFeeCollection,
                    new List<string>
                    {
                        PageComponentsCode.List, PageComponentsCode.Overview
                    }
                },
                {
                    PageCode.StudentFeeReport,
                    new List<string>
                    {
                        PageComponentsCode.List, PageComponentsCode.Overview
                    }
                },
                {
                    PageCode.StudentSession,
                    new List<string>
                    {
                        PageComponentsCode.List
                    }
                },
                {
                    PageCode.Subjects,
                    new List<string>
                    {
                        PageComponentsCode.List, PageComponentsCode.Overview
                    }
                },
                {
                    PageCode.VisistorBook,
                    new List<string>
                    {
                        PageComponentsCode.List, PageComponentsCode.Overview
                    }
                },
                {
                    PageCode.Announcement,
                    new List<string>
                    {
                        PageComponentsCode.List, PageComponentsCode.Overview
                    }
                },
                {
                    PageCode.Exam,
                    new List<string>
                    {
                        PageComponentsCode.List, PageComponentsCode.Overview, PageComponentsCode.Subjects, PageComponentsCode.Result
                    }
                },
                {
                    PageCode.Attendance,
                    new List<string>
                    {
                        PageComponentsCode.List
                    }
                },
                {
                    PageCode.Board,
                    new List<string>
                    {
                        PageComponentsCode.List, PageComponentsCode.Overview
                    }
                },
                {
                    PageCode.ClassAttendanceReport,
                    new List<string>
                    {
                        PageComponentsCode.List
                    }
                },
                {
                    PageCode.ClassFeesReport,
                    new List<string>
                    {
                        PageComponentsCode.List
                    }
                },
                {
                    PageCode.EducationYear,
                    new List<string>
                    {
                        PageComponentsCode.List, PageComponentsCode.Overview
                    }
                },
                {
                    PageCode.PayrollSettings,
                    new List<string>
                    {
                        PageComponentsCode.List, PageComponentsCode.Overview, PageComponentsCode.FinancialYear, PageComponentsCode.SalaryComponents
                    }
                },
                {
                    PageCode.Stream,
                    new List<string>
                    {
                        PageComponentsCode.List, PageComponentsCode.Overview
                    }
                },
                {
                    PageCode.StudentExamReport,
                    new List<string>
                    {
                        PageComponentsCode.List
                    }
                },
                {
                    PageCode.StudentFee,
                    new List<string>
                    {
                        PageComponentsCode.List, PageComponentsCode.Overview
                    }
                },
                {
                    PageCode.StudentPromotion,
                    new List<string>
                    {
                        PageComponentsCode.List
                    }
                },
                {
                    PageCode.Users,
                    new List<string>
                    {
                        PageComponentsCode.List, PageComponentsCode.Overview
                    }
                },
            };
        }
    }
}
