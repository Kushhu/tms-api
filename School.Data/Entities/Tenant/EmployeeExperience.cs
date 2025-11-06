using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace School.Data.Entities
{
    public class EmployeeExperience : ActiveCreateDeleteUpdate
    {
        public Guid EmployeeId { get; set; }

        [Length(5, 255), StringLength(255)]
        public string? InstituteName { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string? ExpCertificateUrl { get; set; }

        [NotMapped]
        public IFormFile? ExpCertificate { get; set; }
        public string? RelievingLetterUrl { get; set; }

        [NotMapped]
        public IFormFile? RelievingLetter { get; set; }


    }
}