using System.ComponentModel.DataAnnotations;

namespace School.Data.Entities
{
    public class EducationYear : ActiveCreateDeleteUpdate
    {
        [Required, Length(2, 100), StringLength(100)]
        public string? Name { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set;}
        public bool IsDefault { get; set; }
    }
}