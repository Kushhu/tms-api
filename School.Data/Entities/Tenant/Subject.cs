using System.ComponentModel.DataAnnotations;

namespace School.Data.Entities
{
    public class Subject : ActiveCreateDeleteUpdate
    {
        [Required, Length(2,50), StringLength(50)]
        public string? Name { get; set; }
    }
}
