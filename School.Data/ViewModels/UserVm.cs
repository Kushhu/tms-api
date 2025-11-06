using School.Data.Entities;

namespace School.Data.ViewModels
{
    public class UserVm : User
    {
        public UserDetail? UserDetail { get; set; }
    }
}
