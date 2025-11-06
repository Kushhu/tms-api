using System.ComponentModel.DataAnnotations;

namespace School.Data.Entities
{
    public class Role : ActiveCreateDeleteUpdate
    {
        [Required, StringLength(50), Length(2,50)]
        public string? RoleName { get; set; }
        [Required, StringLength(3), Length(3, 3)]
        public string? Code { get; set; }
    }

}
