using System.ComponentModel.DataAnnotations;

namespace CURDOPERATIONSLEARNINGS.Models.DTOs
{
    public abstract class BaseStudentDTO
    {
        [Required(ErrorMessage = "Name is required.")]
        [RegularExpression(@"^[A-Za-z\s]+$", ErrorMessage = "Name must contain only alphabets.")]
        [MaxLength(50, ErrorMessage = "Name cannot exceed 50 characters.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Roll number is required.")]
        [RegularExpression(@"^[0-9]{2}[A-Z0-9]{4}[0-9]{4}$", ErrorMessage = "Roll number must be in JNTU K format (e.g., 20KQ1A1234).")]
        public string RollNum { get; set; }
    }
}
