using System.ComponentModel.DataAnnotations;

namespace CURDOPERATIONSLEARNINGS.Models.Entities
{
    public class Student : IValidatableObject
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string RollNum { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            // Name is required
            if (string.IsNullOrWhiteSpace(Name))
            {
                yield return new ValidationResult("Name is required.", new[] { nameof(Name) });
            }
            // Name must contain only alphabets and spaces
            else if (!System.Text.RegularExpressions.Regex.IsMatch(Name, "^[A-Za-z\\s]+$"))
            {
                yield return new ValidationResult("Name must contain only alphabets.", new[] { nameof(Name) });
            }
            // Name max length 50
            else if (Name.Length > 50)
            {
                yield return new ValidationResult("Name cannot exceed 50 characters.", new[] { nameof(Name) });
            }

            // RollNum is required
            if (string.IsNullOrWhiteSpace(RollNum))
            {
                yield return new ValidationResult("Roll number is required.", new[] { nameof(RollNum) });
            }
            // RollNum must match JNTU K format (e.g., 20KQ1A1234)
            else if (!System.Text.RegularExpressions.Regex.IsMatch(RollNum, "^[0-9]{2}KQ1A[0-9]{4}$"))
            {
                yield return new ValidationResult("Roll number must be in JNTU K format (e.g., 20KQ1A1234).", new[] { nameof(RollNum) });
            }
        }
    }
}
