using System.Security.Claims;

namespace School.JWT
{
    public class AnonymousCaller : ICallerService
    {
        public Guid UserUid { get; }
        public Guid TenantId { get; }
        public string Role { get; }
        public string InfoCode { get; }

        public AnonymousCaller()
        {
            UserUid = Guid.Empty;
            Role = string.Empty;
            TenantId = Guid.Empty;
            InfoCode = string.Empty;
        }

        public ICallerService GetUserClaim()
        {
            return new AuthenticatedCaller(ClaimsPrincipal.Current!);
        }
    }
}
