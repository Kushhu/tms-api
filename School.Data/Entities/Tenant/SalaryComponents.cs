using School.Data.Enums;
using System.ComponentModel.DataAnnotations;

namespace School.Data.Entities
{
    public class SalaryComponents : ActiveCreateDeleteUpdate
    {
        [Required]
        public string? Name { get; set; }
        
        [Required]
        public Guid? Base { get; set; }
 
        [Required]
        public bool ValueType { get; set; }
        
        [Required]
        public int Value { get; set; }
        
        [Required]
        public int? SortIndex { get; set; }
        
        [Required]
        public string Code { get; set; }
   
        [Required]
        public SalaryComponentType ComponentType { get; set; }
    }
}
