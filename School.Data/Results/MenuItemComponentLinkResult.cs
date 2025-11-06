
using School.Data.Entities;

namespace School.Data.Results
{
    public class MenuItemComponentLinkResult : MenuItem
    {
        public List<MenuItemComponentLink>? Components { get; set; }

        public MenuItemComponentLinkResult(MenuItem item)
        {
            Name = item.Name;
            Label = item.Label;
            Code = item.Code;
            Url = item.Url;
            Icon = item.Icon;
            MenuId = item.MenuId;
            Code = item.Code;
            Uid = item.Uid;
            TenantId = item.TenantId;
            IsActive = item.IsActive;
            CreatedBy = item.CreatedBy;
            CreatedOn = item.CreatedOn;
            UpdatedBy = item.UpdatedBy;
            UpdatedOn = item.UpdatedOn;
            IsDeleted = item.IsDeleted;
            DeletedOn = item.DeletedOn;
        }

    }
}
