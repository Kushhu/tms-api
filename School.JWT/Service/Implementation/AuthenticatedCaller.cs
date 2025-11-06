using School.Core.Helper;
using System.Security.Claims;

namespace School.JWT
{
    public class AuthenticatedCaller : ICallerService
    {
        public Guid UserUid { get; }
        public Guid TenantId { get; }
        public string Role { get; }
        public string InfoCode { get; }

        public AuthenticatedCaller(ClaimsPrincipal principal)
        {
            UserUid = Guid.Parse(principal.FindFirst(nameof(Claim.UserId))!.Value);
            Role = Security.Decrypt(Convert.ToString(principal.FindFirst(nameof(Claim.Role))!.Value));
            TenantId = Guid.Parse(principal.FindFirst(nameof(Claim.TenantId))!.Value);
            InfoCode = principal.FindFirst(nameof(Claim.InfoCode))!.Value;
        }

        public ICallerService GetUserClaim()
        {
            return new AuthenticatedCaller(ClaimsPrincipal.Current!);
        }
    }
}
