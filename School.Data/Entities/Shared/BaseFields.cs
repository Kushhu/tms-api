using School.Data.Helpers;
using System.ComponentModel.DataAnnotations;

namespace School.Data.Entities
{
    public class ActiveCreateDeleteUpdate
    {
        [Key]
        public Guid Uid { get; set; }
        public Guid TenantId { get; set; }
        public bool IsActive { get; set; } = true;
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; } = Utility.GetCurrentDateTime();
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; } = Utility.GetCurrentDateTime();
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedOn { get; set; }
    }

    public class MasterBase : ActiveCreateDeleteUpdate
    {
        public string? Name { get; set; }
        public string? Code { get; set; }
        public string? Description { get; set; }
    }
}
