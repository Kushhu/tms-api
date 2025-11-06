using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace School.Data.Entities
{
    public class School : ActiveCreateDeleteUpdate, ITenant
    {
        [Required, Length(5, 500), StringLength(500)]
        public string? Name { get; set; }

        [Length(5, 500), StringLength(500)]
        public string? TagLine { get; set; }

        [Length(0, 15), StringLength(15)]
        public string? Phone1 { get; set; }

        [Length(0, 15), StringLength(15)]
        public string? Phone2 { get; set; }

        [EmailAddress, Length(0, 255), StringLength(255)]
        public string? Email { get; set; }

        [Length(0, 50), StringLength(50)]
        public string? RegistrationNo { get; set; }

        [Length(5, 500), StringLength(500)]
        public string? Address1 { get; set; }

        [Length(0, 500), StringLength(500)]
        public string? Address2 { get; set; }

        [StringLength(7), Length(1, 7)]
        public string? Country { get; set; }

        [StringLength(15), Length(1, 15)]
        public string? State { get; set; }

        [StringLength(15), Length(1, 15)]
        public string? District { get; set; }

        [StringLength(15), Length(1, 15)]
        public string? City { get; set; }

        [StringLength(15), Length(1, 15)]
        public string? Village { get; set; }

        [StringLength(6), Length(6, 6)]
        public string? Pin { get; set; }
        public string? LogoUrl { get; set; }

        [NotMapped]
        public IFormFile? Logo { get; set; }
        public Guid? ThemeId { get; set; }

        [Length(0, 15), StringLength(15)]
        public string? Landline { get; set; }
        public Guid MenuTemplateId { get; set; }
    }
}
