using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CURDOPERATIONSLEARNINGS.Models.Entities
{
    [Index(nameof(FirstName), nameof(LastName), IsUnique = true, Name = "IX_User_FirstLastName_Unique")]
    [Index(nameof(Email), IsUnique = true, Name = "IX_User_Email_Unique")]
    [Index(nameof(PhoneNumber), IsUnique = true, Name = "IX_User_Phone_Unique")]
    [Index(nameof(UserName), IsUnique = true, Name = "IX_User_UserName_Unique")]
    [Table("Users")]
    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UserId { get; set; }


        [Column("First_Name", TypeName = "nvarchar(50)")]
        [MaxLength(50)]
        [Required(ErrorMessage = "First name is required.")]
        [StringLength(50, MinimumLength =3,ErrorMessage ="Name must be between 3 and 50 characters")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Last name is required.")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "user name is required.")]
        [RegularExpression(@"^[a-zA-Z0-9_]{5,20}$", ErrorMessage = "Username must be 5-20 characters, alphanumeric with underscores.")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Email address is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Phone number is required.")]
        [Phone]
        public string PhoneNumber { get; set;  }

        [Required(ErrorMessage = "Password is required.")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must have at least 1 uppercase, 1 lowercase, 1 special character and be 6+ characters long.")]
        [RegularExpression(@"^(?=.*[A-Z])(?=.*[a-z])(?=.*[^a-zA-Z0-9]).{6,}$")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Confirm password is required.")]
        [Compare("Password", ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; }

        [Range(18, 65, ErrorMessage = "Age must be between 18 and 65.")]
        public int Age { get; set; }

        [Required(ErrorMessage = "Salary is required.")]
        [Range(10000, 1000000, ErrorMessage = "Salary must be between ₹10,000 and ₹10,00,000.")]
        [Precision(18, 2)]
        public decimal Salary { get; set; }

        [Url(ErrorMessage = "Invalid website URL.")]
        public string? Website { get; set; }

        [DataType(DataType.Date)]
        [PresentDate(ErrorMessage= "Date must be in the past or present ")]
        public DateTime DOB { get; set; }

        [Required(ErrorMessage = "Job role is required")]
        [EnumDataType(typeof(JobRole), ErrorMessage = "Invalid job role")]
        public JobRole Role { get; set; }

        [CustomValidation]
        public string CustomField { get; set; }


    }
}

public enum JobRole
{
    Developer,
    Manager,
    Tester,
    Analyst
}

public class PresentDateAttribute : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        if(value is DateTime dateTime)
        {
            return dateTime < DateTime.Now; 
        }
        return false; 
    }
}

public class CustomValidationAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        // Custom Validation logic
        if(value != null && value.ToString().Contains(""))
        {
            return new ValidationResult("The value is invalid.");
        }
        return ValidationResult.Success;
    }
}
