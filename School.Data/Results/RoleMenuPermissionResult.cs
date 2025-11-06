using School.Data.Entities;

namespace School.Data.Results
{
    public class MenuItemPermission: ActiveCreateDeleteUpdate
    {
        public Guid MenuItemId { get; set; }
        public string? MenuItemName { get; set; }
        public bool IsFull { get; set; }
        public bool IsView { get; set; }
        public bool IsAdd { get; set; }
        public bool IsEdit { get; set; }
        public bool IsDelete { get; set; }
        public List<MenuItemComponentPermission> Components { get; set; } = new List<MenuItemComponentPermission>();
    }

    public class MenuItemComponentPermission : ActiveCreateDeleteUpdate
    {
        public Guid ComponentId { get; set; }
        public string? ComponentName { get; set; }
        public bool IsFull { get; set; }
        public bool IsView { get; set; }
        public bool IsAdd { get; set; }
        public bool IsEdit { get; set; }
        public bool IsDelete { get; set; }
    }


    public class MenuPermission
    {
        public Guid MenuId { get; set; }
        public string? MenuName { get; set; }
        public bool IsFull { get; set; }
        public bool IsView { get; set; }
        public bool IsAdd { get; set; }
        public bool IsEdit { get; set; }
        public bool IsDelete { get; set; }
        public List<MenuItemPermission> MenuItems { get; set; } = new List<MenuItemPermission>();
    }

    public class RoleMenuPermissionResult
    {
        public Guid RoleId { get; set; }
        public List<MenuPermission> Entity { get; set; } = new List<MenuPermission>();
    }
}
