using Microsoft.AspNetCore.Http;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace School.Data.Entities
{
    public class Student : ActiveCreateDeleteUpdate
    {
        [Required, StringLength(255), Length(2, 255)]
        public string? FirstName { get; set; } 

        [StringLength(255), Length(1, 255)]
        public string? MiddleName { get; set; }

        [Required, StringLength(255), Length(1, 255)]
        public string? LastName { get; set; } 

        [Required, StringLength(50), Length(3, 50)]
        public string? UniqueNo { get; set; } 

        public Guid? ClassId { get; set; }

        public DateTime AdmissionDate { get; set; } 

        [Required, StringLength(15), Length(10, 15)]
        public string? Phone1 { get; set; } 

        [StringLength(15), Length(10, 15)]
        public string? Phone2 { get; set; }

        [EmailAddress, StringLength(255), Length(5, 255)]
        public string? Email { get; set; } 

        [Required]
        public DateTime DateOfBirth { get; set; }
        public string? BirthPlace { get; set; }
        public bool IsOrphan { get; set; }

        public Guid? ReligionId { get; set; }

        public Guid? CastId { get; set; }

        public Guid? CastCategoryId { get; set; }

        [StringLength(10), Length(1, 10)]
        public string? BloodGroup { get; set; }

        [StringLength(100), Length(2, 100)]
        public string? Reference { get; set; }

        [StringLength(100), Length(2, 100)]
        public string? MotherTongue { get; set; }

        [StringLength(100), Length(2, 100)]
        public string? Nationality { get; set; }

        public string? CurrentAddressLine1 { get; set; }
        public string? CurrentAddressLine2 { get; set; }

        [StringLength(15), Length(1, 15)]
        public string? CurrentCountry { get; set; }

        [StringLength(15), Length(1, 15)]
        public string? CurrentState { get; set; }

        [StringLength(15), Length(1, 15)]
        public string? CurrentDistrict { get; set; }

        [StringLength(15), Length(1, 15)]
        public string? CurrentCity { get; set; }

        [StringLength(15), Length(1, 15)]
        public string? CurrentVillage { get; set; }

        [StringLength(6), Length(6, 6)]
        public string? CurrentPin { get; set; }
        public bool IsCurrentIsPermanent { get; set; }
        public string? PermanentAddressLine1 { get; set; }
        public string? PermanentAddressLine2 { get; set; }

        [StringLength(15), Length(1, 15)]
        public string? PermanentCountry { get; set; }

        [StringLength(15), Length(1, 15)]
        public string? PermanentState { get; set; }

        [StringLength(15), Length(1, 15)]
        public string? PermanentDistrict { get; set; }

        [StringLength(15), Length(1, 15)]
        public string? PermanentCity { get; set; }

        [StringLength(15), Length(1, 15)]
        public string? PermanentVillage { get; set; }

        [StringLength(6), Length(6, 6)]
        public string? PermanentPin { get; set; }

        public string? ProfileUrl { get; set; }

        [NotMapped]
        public IFormFile? Profile { get; set; }
        public Guid? GenderId { get; set; }
    }
}