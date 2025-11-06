using System.ComponentModel.DataAnnotations;

namespace School.Data.Entities
{
    public class StudentEducation : ActiveCreateDeleteUpdate
    {
        public Guid StudentId { get; set; }
        public Guid DegreeId { get; set; }
        public int StartMonth { get; set; }
        public int EndMonth { get; set; }
        public int StartYear { get; set; }
        public int EndYear { get; set; }

        public bool IsCurrent { get; set; }

        [Length(1, 10), StringLength(10)]
        public string? Result { get; set; }

        [Length(5, 255), StringLength(255)]
        public string? InstituteName { get; set; }
        public string? CertificatePath { get; set; }
    }
}