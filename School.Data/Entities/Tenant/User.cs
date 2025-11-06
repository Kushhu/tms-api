using System.ComponentModel.DataAnnotations;

namespace School.Data.Entities
{
    public class User : ActiveCreateDeleteUpdate, ITenant
    {
        [Required, Length(5, 255), StringLength(255)]
        public string UserName { get; set; }
        public Guid SchoolId { get; set; }

        [Required, Length(5, 255), StringLength(255)]
        public string Name { get; set; }

        [Required, Length(5, 255), StringLength(255)]
        public string Email { get; set; }

        [Length(10, 20), StringLength(20)]
        public string? Phone { get; set; }

        [Required, Length(8, 500), StringLength(500)]
        public string? Password { get; set; }

        [Length(3, 20), StringLength(20)]
        public string Role { get; set; }

        public bool IsForceResetPassword { get; set; }

        public bool IsEmailVerified { get; set; }

        public bool IsPhoneVerified { get; set; }
        public string? InfoCode { get; set; }
        public Guid InfoId { get; set; }
    }
}