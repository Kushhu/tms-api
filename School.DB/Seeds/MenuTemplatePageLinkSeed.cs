using School.Data.Entities;
using School.DB.Context;

namespace School.DB.Seeds
{
    public class MenuTemplatePageLinkSeed : BaseSeed
    {
        public MenuTemplatePageLinkSeed(TenantContext context) : base(context)
        { 
        }

        public override void Init()
        {
            if (context.MenuTemplatePageLink.Any())
            {
                return;
            }

            MenuTemplates menuTemplate = context.MenuTemplates.Where(t => !t.IsDeleted && t.IsDefault).FirstOrDefault()!;
            Dictionary<string, Page> pages = context.Page.Where(p => !p.IsDeleted).ToDictionary(p => p.Code!, p => p);
            Dictionary<string, PageComponent> pageComponents = context.PageComponent.Where(p => !p.IsDeleted).ToDictionary(p => p.Code!, p => p);
            Dictionary<string, School.Data.Entities.Action> actions = context.Action.Where(a => !a.IsDeleted).ToDictionary(a => a.Code!, a => a);
            Dictionary<string, Role> roles = context.Role.Where(r => !r.IsDeleted).ToDictionary(r => r.Code!, r => r);

            Dictionary<Guid, PageComponentLink> pageComponentLinkMappings = context.PageComponentLink.Where(p => !p.IsDeleted).ToDictionary(p => p.PageId, p => p);
            Dictionary<Guid, PageActionLink> pageActionLinkMappings = context.PageActionLink.Where(p => !p.IsDeleted).ToDictionary(p => p.PageId, p => p);

            IList<MenuTemplatePageLink> menuTemplatePageLinks = [];
        }
    }
}
