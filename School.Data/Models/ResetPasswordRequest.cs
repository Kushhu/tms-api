using System.ComponentModel.DataAnnotations;

namespace School.Data.Models
{
    public class ResetPasswordRequest
    {
        [Required]
        public string Password { get; set; }
    }
}
