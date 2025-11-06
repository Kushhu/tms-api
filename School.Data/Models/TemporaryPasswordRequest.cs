using System.ComponentModel.DataAnnotations;

namespace School.Data.Models
{
    public class TemporaryPasswordRequest
    {
        [Required]
        public Guid TenantId { get; set; }

        [Required]
        public Guid UserId { get; set; }
    }
}