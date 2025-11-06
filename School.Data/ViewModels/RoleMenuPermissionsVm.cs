using School.Data.Results;

namespace School.Data.ViewModels
{
    public class RoleMenuPermissionsVm
    {
        public Guid RoleId { get; set; }
        public List<MenuPermission> Menus { get; set; }
    }
}
