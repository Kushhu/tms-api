using System.ComponentModel.DataAnnotations;

namespace School.Data.Entities
{
    public class StudentGuardian : ActiveCreateDeleteUpdate
    {
        public Guid StudentId { get; set; }

        public Guid RelationId { get; set; }

        [Required, StringLength(255), Length(3, 255)]
        public string FirstName { get; set; }

        [StringLength(255), Length(3, 255)]
        public string? MiddleName { get; set; }

        [Required, StringLength(255), Length(3, 255)]
        public string LastName { get; set; }

        [StringLength(15), Length(10, 15)]
        public string? Phone { get; set; }

        [EmailAddress, StringLength(255), Length(5, 255)]
        public string? Email { get; set; }

        [StringLength(255), Length(3, 255)]
        public string? Occupation { get; set; }


        [StringLength(255), Length(3, 255)]
        public string? Education { get; set; }


        [StringLength(255), Length(3, 255)]
        public string? Income { get; set; }


        [StringLength(255), Length(3, 255)]
        public string? Place { get; set; }
    }
}