using School.Data.Constants;
using School.Data.Entities;
using School.Data.Helpers;
using School.DB.Context;

namespace School.DB.Seeds
{
    public class PageActionLinkSeeds : BaseSeed
    {
        public PageActionLinkSeeds(TenantContext context) : base(context)
        {
        }

        public override void Init()
        {
            IList<PageActionLink> pageActionLinks = [];

            if(context.PageActionLink.Count() == 0)
            {
                Dictionary<string, Page> pages = context.Page.Where(p => !p.IsDeleted).ToDictionary(p => p.Code!, p => p);
                Dictionary<string, School.Data.Entities.Action> actions = context.Action.Where(a => !a.IsDeleted).ToDictionary(a => a.Code!, a => a);

                Dictionary<string, List<string>> pageActionMappings = GetSeedsData();

                foreach (var mapping in pageActionMappings)
                {
                    if (!pages.TryGetValue(mapping.Key, out Page? page))
                    {
                        continue;
                    }

                    foreach (var actionCode in mapping.Value)
                    {
                        if (!actions.TryGetValue(actionCode, out School.Data.Entities.Action? action))
                        {
                            continue;
                        }

                        pageActionLinks.Add(CreatePageActionLink(page.Uid, action.Uid));
                    }
                }

                context.PageActionLink.AddRange(pageActionLinks);
                context.SaveChanges();
            };
        }

        private PageActionLink CreatePageActionLink(Guid pageId, Guid actionId)
        {
            return new PageActionLink
            {
                Uid = new Guid(Guid.NewGuid().ToString()),
                PageId = pageId,
                ActionId = actionId,
                CreatedOn = Utility.GetCurrentDateTime(),
                IsDeleted = false,
                IsActive = true
            };
        }

        private Dictionary<string, List<string>> GetSeedsData() {
            return new Dictionary<string, List<string>>
            {
                {
                    PageCode.Class,
                    new List<string>
                    {
                        ActionCode.Add, ActionCode.Delete, ActionCode.Info, ActionCode.Search, ActionCode.Update
                    }
                },
                {
                    PageCode.Division,
                    new List<string>
                    {
                        ActionCode.Add, ActionCode.Delete, ActionCode.Info, ActionCode.Search, ActionCode.Update
                    }
                },
                {
                    PageCode.Employee,
                    new List<string>
                    {
                        ActionCode.Add, ActionCode.Delete, ActionCode.Info, ActionCode.Search, ActionCode.Update, ActionCode.Download, ActionCode.Upload
                    }
                },
                {
                    PageCode.FeeComponent,
                    new List<string>
                    {
                        ActionCode.Add, ActionCode.Delete, ActionCode.Info, ActionCode.Search, ActionCode.Update
                    }
                },
                {
                    PageCode.FeeCollectionReport,
                    new List<string>
                    {
                        ActionCode.Download
                    }
                },
                {
                    PageCode.Holidays,
                    new List<string>
                    {
                        ActionCode.Add, ActionCode.Delete, ActionCode.Info, ActionCode.Search, ActionCode.Update
                    }
                },
                {
                    PageCode.Inquiry,
                    new List<string>
                    {
                        ActionCode.Add, ActionCode.Delete, ActionCode.Info, ActionCode.Search, ActionCode.Update, ActionCode.Approve
                    }
                },
                {
                    PageCode.LeaveRequest,
                    new List<string>
                    {
                        ActionCode.Add, ActionCode.Reject, ActionCode.Info, ActionCode.View
                    }
                },
                {
                    PageCode.LeaveType,
                    new List<string>
                    {
                        ActionCode.Add, ActionCode.Update, ActionCode.Info, ActionCode.Delete, ActionCode.Search
                    }
                },
                {
                    PageCode.Medium,
                    new List<string>
                    {
                        ActionCode.Add, ActionCode.Delete, ActionCode.Info, ActionCode.Search, ActionCode.Update
                    }
                },
                {
                    PageCode.MyLeave,
                    new List<string>
                    {
                        ActionCode.Add, ActionCode.Approve, ActionCode.Cancel, ActionCode.Info, ActionCode.Reject, ActionCode.Update
                    }
                },
                {
                    PageCode.MyPayroll,
                    new List<string>
                    {
                        ActionCode.Info
                    }
                },
                {
                    PageCode.NotificationList,
                    new List<string>
                    {
                        ActionCode.Add
                    }
                },
                {
                    PageCode.NotificationType,
                    new List<string>
                    {
                        ActionCode.Add, ActionCode.Delete, ActionCode.Info, ActionCode.Search, ActionCode.Update
                    }
                },
                {
                    PageCode.payroll,
                    new List<string>
                    {
                        ActionCode.Add, ActionCode.Download, ActionCode.Info, ActionCode.Pay, ActionCode.Update
                    }
                },
                {
                    PageCode.Policy,
                    new List<string>
                    {
                        ActionCode.Add, ActionCode.Delete, ActionCode.Info, ActionCode.Search, ActionCode.View
                    }
                },
                {
                    PageCode.Section,
                    new List<string>
                    {
                        ActionCode.Add, ActionCode.Delete, ActionCode.Info, ActionCode.Search, ActionCode.Update
                    }
                },
                {
                    PageCode.Session,
                    new List<string>
                    {
                        ActionCode.Add
                    }
                },
                {
                    PageCode.Shift,
                    new List<string>
                    {
                        ActionCode.Add, ActionCode.Delete, ActionCode.Info, ActionCode.Search, ActionCode.Update
                    }
                },
                {
                    PageCode.Student,
                    new List<string>
                    {
                        ActionCode.Add, ActionCode.Delete, ActionCode.Info, ActionCode.Search, ActionCode.Update, ActionCode.Download, ActionCode.Upload
                    }
                },
                {
                    PageCode.StudentFeeCollection,
                    new List<string>
                    {
                        ActionCode.Add, ActionCode.Delete, ActionCode.Info, ActionCode.Search, ActionCode.Update
                    }
                },
                {
                    PageCode.Subjects,
                    new List<string>
                    {
                        ActionCode.Add, ActionCode.Delete, ActionCode.Info, ActionCode.Search, ActionCode.Update
                    }
                },
                {
                    PageCode.VisistorBook,
                    new List<string>
                    {
                        ActionCode.Add, ActionCode.Delete, ActionCode.Download, ActionCode.Info, ActionCode.Search, ActionCode.Update, ActionCode.Upload
                    }
                },
                {
                    PageCode.Announcement,
                    new List<string>
                    {
                        ActionCode.Add, ActionCode.Delete, ActionCode.Info, ActionCode.Search, ActionCode.Update
                    }
                },
                {
                    PageCode.Exam,
                    new List<string>
                    {
                        ActionCode.Add, ActionCode.Delete, ActionCode.Info, ActionCode.Search, ActionCode.Update
                    }
                },
                {
                    PageCode.Board,
                    new List<string>
                    {
                        ActionCode.Add, ActionCode.Delete, ActionCode.Info, ActionCode.Search, ActionCode.Update
                    }
                },
                {
                    PageCode.EducationYear,
                    new List<string>
                    {
                        ActionCode.Add, ActionCode.Delete, ActionCode.Info, ActionCode.Search, ActionCode.Update
                    }
                },
                {
                    PageCode.PayrollSettings,
                    new List<string>
                    {
                        ActionCode.Add, ActionCode.Delete, ActionCode.Update
                    }
                },
                {
                    PageCode.Stream,
                    new List<string>
                    {
                        ActionCode.Add, ActionCode.Delete, ActionCode.Info, ActionCode.Search, ActionCode.Update
                    }
                },
                {
                    PageCode.StudentFee,
                    new List<string>
                    {
                        ActionCode.Info
                    }
                },
                {
                    PageCode.StudentPromotion,
                    new List<string>
                    {
                        ActionCode.Info
                    }
                },
                {
                    PageCode.Users,
                    new List<string>
                    {
                        ActionCode.Add, ActionCode.Delete, ActionCode.Info, ActionCode.Search, ActionCode.Update
                    }
                },
                {
                    PageCode.ClassStudentReport,
                    new List<string>
                    {
                        ActionCode.Download
                    }
                },
                {
                    PageCode.ClassAttendanceReport,
                    new List<string>
                    {
                        ActionCode.Download
                    }
                },
                {
                    PageCode.ClassFeesReport,
                    new List<string>
                    {
                        ActionCode.Download
                    }
                },
                {
                    PageCode.StudentAttendanceReport,
                    new List<string>
                    {
                        ActionCode.Download, ActionCode.Info
                    }
                },
                {
                    PageCode.StudentExamReport,
                    new List<string>
                    {
                        ActionCode.Download, ActionCode.Info
                    }
                },
                {
                    PageCode.StudentFeeReport,
                    new List<string>
                    {
                        ActionCode.Download, ActionCode.Info
                    }
                }
            };
        }
    }
}
