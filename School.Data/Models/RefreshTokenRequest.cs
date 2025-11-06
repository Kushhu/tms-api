using System.ComponentModel.DataAnnotations;

namespace School.Data.Models
{
    public class RefreshTokenRequest
    {
        [Required]
        public string RefreshToken { get; set; }
    }
}
