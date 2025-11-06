using School.Data.Helpers;
using System.ComponentModel.DataAnnotations;

namespace School.Data.Entities
{
    public partial class ErrorLog
    {
        [Key, Required]
        public long ErrorLogId { get; set; }
        public DateTime CreatedTime { get; set; } = Utility.GetCurrentDateTime();
        public string? Message { get; set; }
        public string? Source { get; set; }
        public string? StackTrace { get; set; }
        public string? Referal { get; set; }
        public string? InnerException { get; set; }
        public Guid? UserId { get; set; }
    }
}
