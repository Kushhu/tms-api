using School.Data.Constants;
using System.ComponentModel.DataAnnotations;

namespace School.Data.Entities
{
    public partial class SelectOption : ActiveCreateDeleteUpdate
    {
        public Guid CategoryId { get; set; }

        [Required, StringLength(100, ErrorMessage = Message.NameLengthError)]
        public string? Name { get; set; }

        [Required, StringLength(5, ErrorMessage = Message.CodeLength5Error)]
        public string? CategoryCode { get; set; }

        [StringLength(3, ErrorMessage = Message.CodeLength3Error)]
        public string? OptionCode { get; set; }

        public bool IsDefault { get; set; }

        public long ParentId { get; set; }

        public string? Value { get; set; }

        public int SortOrder { get; set; }
    }
}