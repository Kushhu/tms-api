namespace School.JWT
{
    public interface ICallerService
    {
        public Guid UserUid { get; }
        public Guid TenantId { get; }
        public string Role { get; }
        public string InfoCode { get; }
    }
}
