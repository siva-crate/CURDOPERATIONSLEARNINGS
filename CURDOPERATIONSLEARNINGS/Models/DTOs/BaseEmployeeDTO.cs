using System.ComponentModel.DataAnnotations;

namespace CURDOPERATIONSLEARNINGS.Models.DTOs
{
    public abstract class BaseEmployeeDTO
    {
        [Required]
        [StringLength(100)]
        public required string Name { get; set; }

        public string DepartmentName { get; set; }

        [EmailAddress]
        public required string Email { get; set; }

        [RegularExpression(@"^[0-9]{10}$")]
        public string? Phone { get; set; }

        [Range(0,10000000)]
        public decimal Salary { get; set; }
    }
}

