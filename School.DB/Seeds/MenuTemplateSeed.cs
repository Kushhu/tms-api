using School.Data.Entities;
using School.Data.Helpers;
using School.DB.Context;

namespace School.DB.Seeds
{
    public class MenuTemplateSeed : BaseSeed
    {
        public MenuTemplateSeed(TenantContext tenantContext) : base(tenantContext)
        { 
        }

        public override void Init()
        {
            IList<MenuTemplates> menuTemplates = new List<MenuTemplates>();

            if (context.MenuTemplates.Count() == 0)
            {
                menuTemplates.Add(new MenuTemplates() 
                {
                    Uid = new Guid(Guid.NewGuid().ToString()),
                    Name = "Default Menu Template",
                    IsDefault = true,
                    Description = "This is default menu template for all school",
                    CreatedOn = Utility.GetCurrentDateTime(),
                    IsDeleted = false,
                    IsActive = true,
                });

                context.MenuTemplates.AddRange(menuTemplates);
                context.SaveChanges();
            }
        }
    }
}
