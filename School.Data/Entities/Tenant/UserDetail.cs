using System.ComponentModel.DataAnnotations;

namespace School.Data.Entities
{
    public class UserDetail : ActiveCreateDeleteUpdate, ITenant
    {
        [Required]
        public Guid UserId { get; set; }

        [Required, Length(2, 255), StringLength(255)]
        public string FirstName { get; set; }

        [Length(2, 255), StringLength(255)]
        public string? MiddleName { get; set; }

        [Length(2, 255), StringLength(255)]
        public string? LastName { get; set; }

        [Required, Length(3, 255), StringLength(255)]
        public string Email { get; set; }

        [Required, Length(5, 20), StringLength(20)]
        public string Phone { get; set; }

        [Length(3, 5), StringLength(5)]
        public string? Gender { get; set; }

        public DateTime BirthDate { get; set; }

        public DateTime JoiningDate { get; set; }

        [Length(3, 200), StringLength(200)]
        public string Address1 { get; set; }

        public string? Address2 { get; set; }

        [StringLength(20)]
        public string? CountryCode { get; set; }

        [StringLength(20)]
        public string? StateCode { get; set; }

        [StringLength(20)]
        public string? DistrictCode { get; set; }

        [StringLength(20)]
        public string? CityCode { get; set; }

        public int Pin { get; set; }

        [Length(3, 20), StringLength(20)]
        public string? Pan { get; set; }

        public double Salary { get; set; }

        [Length(3, 200), StringLength(200)]
        public string? EmergencyContactPersonName { get; set; }

        [Length(3, 20), StringLength(20)]
        public string? EmergencyContactPersonPhone { get; set; }
    }
}
