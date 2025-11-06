using System.ComponentModel.DataAnnotations;

namespace School.Data.Entities
{
    public class FeeComponent : ActiveCreateDeleteUpdate
    {
        [Required, Length(2, 100), StringLength(100)]
        public string? Name { get; set; }

        public decimal DefaultAmount { get; set; }

        [Required]
        public bool IsRequired { get; set; }
    }
}