using System.ComponentModel.DataAnnotations;

namespace CURDOPERATIONSLEARNINGS.Models.DTOs
{
    public abstract class BaseEmployeeDTO
    {
        [Required(ErrorMessage = "Name is required.")]
        [StringLength(100, ErrorMessage = "Name must be between 1 and 100 characters.")]
        public required string Name { get; set; }

        [Required(ErrorMessage = "Department name is required.")]
        public string DepartmentName { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public required string Email { get; set; }

        [RegularExpression(@"^[0-9]{10}$", ErrorMessage = "Phone number must be 10 digits.")]
        public string? Phone { get; set; }

        [Range(0, 10000000, ErrorMessage = "Salary must be between 0 and 10,000,000.")]
        public decimal Salary { get; set; }
    }
}

