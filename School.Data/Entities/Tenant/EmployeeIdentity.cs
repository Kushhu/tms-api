using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace School.Data.Entities
{
    public class EmployeeIdentity : ActiveCreateDeleteUpdate
    {
        public Guid EmployeeId { get; set; }

        [Length(12, 16), StringLength(16)]
        public string? Aadhaar { get; set; }
        public string? AadhaarFrontUrl { get; set; }

        [NotMapped]
        public IFormFile? AadhaarFront { get; set; }
        public string? AadhaarBackUrl { get; set; }

        [NotMapped]
        public IFormFile? AadhaarBack { get; set; }

        [Length(3, 10), StringLength(10)]
        public string? PanNumber { get; set; }
        public string? PanUrl { get; set; }

        [NotMapped]
        public IFormFile? Pan { get; set; }
        public bool IsPassportAvailable { get; set; }

        //[Length(5, 16), StringLength(16)]
        public string? PassportNumber { get; set; }

        public DateTime? PassportExpiry { get; set; }
    }
}