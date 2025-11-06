namespace School.Data.Entities
{
    public class UserRole : ActiveCreateDeleteUpdate
    {
        public Guid UserId { get; set; }
        public Guid RoleId { get; set; }
    }
}
