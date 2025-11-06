using School.Data.Constants;
using School.Data.Helpers;
using System.ComponentModel.DataAnnotations;

namespace School.Data.Entities
{
    public class Tenant
    {   
        [Key]
        public Guid Uid { get; set; }

        [Required]
        [StringLength(255, ErrorMessage = Message.StringLength255)]
        public string Name { get; set; }
        public string? Description { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }

        [Required]
        public string ConnectionString { get; set; }
        public bool IsActive { get; set; } = true;
        public long CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; } = Utility.GetCurrentDateTime();
        public long UpdatedBy { get; set; }
        public DateTime UpdatedOn { get; set; } = Utility.GetCurrentDateTime();
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedOn { get; set; }
    }
}
