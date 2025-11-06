using System.ComponentModel.DataAnnotations;

namespace School.Data.Entities
{
    public class RefreshToken : ActiveCreateDeleteUpdate, ITenant
    {
        public Guid UserId { get; set; }
        public string? TokenRefresh { get; set; }
        public string? Token { get; set; }
        public DateTime? ExpireOn { get; set; }
    }
}
