using System.ComponentModel.DataAnnotations;

namespace School.Data.Entities
{
    public class Location : ActiveCreateDeleteUpdate
    {
        [Required, StringLength(6), Length(6,6)]
        public string Pincode { get; set; }

        [Required, StringLength(100)]
        public string District { get; set; }

        [Required, StringLength(100)]
        public string State { get; set; }
    }
}
