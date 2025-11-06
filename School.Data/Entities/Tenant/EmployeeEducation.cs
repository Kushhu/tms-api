using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace School.Data.Entities
{
    public class EmployeeEducation : ActiveCreateDeleteUpdate
    {
        public Guid EmployeeId { get; set; }
        public Guid DegreeId { get; set; }
        public int StartMonth { get; set; }
        public int EndMonth { get; set; }
        public int StartYear { get; set; }
        public int EndYear { get; set; }

        [Length(1, 10), StringLength(10)]
        public string? Result { get; set; }

        [Length(5, 255), StringLength(255)]
        public string? InstituteName { get; set; }
        public string? CertificatePath { get; set; }
        [NotMapped]
        public IFormFile? Certificate { get; set; }
        public Guid ResultTypeId { get; set; }
    }
}