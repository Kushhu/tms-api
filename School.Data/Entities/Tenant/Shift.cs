using System.ComponentModel.DataAnnotations;

namespace School.Data.Entities
{
    public class Shift : ActiveCreateDeleteUpdate
    {
        [Required, Length(2, 100), StringLength(100)]
        public string? Name { get; set; }

        public string? StartTime { get; set; }
        public string? EndTime { get; set; }
    }
}