## For the field is required
[Required]

## Most Frequently Used Data Validations in C# (.NET)

### 1. [Required]
Ensures the property is not null or empty.
```csharp
[Required]
public string Name { get; set; }
```

### 2. [StringLength]
Sets minimum and/or maximum length for strings.
```csharp
[StringLength(100, MinimumLength = 2)]
public string Name { get; set; }
```

### 3. [MinLength] / [MaxLength]
Sets minimum/maximum length for strings.
```csharp
[MinLength(2)]
[MaxLength(100)]
public string DepartmentName { get; set; }
```

### 4. [Range]
Sets minimum and maximum value for numbers.
```csharp
[Range(0, 1000000)]
public decimal Salary { get; set; }
```

### 5. [EmailAddress]
Validates email format.
```csharp
[EmailAddress]
public string Email { get; set; }
```

### 6. [Phone]
Validates phone number format.
```csharp
[Phone]
public string Phone { get; set; }
```

### 7. [RegularExpression]
Validates with a regex pattern.
```csharp
[RegularExpression(@"^[0-9]{10}$")]
public string Phone { get; set; }
```

### 8. [Compare]
Compares two properties for equality.
```csharp
[Compare("Email")]
public string ConfirmEmail { get; set; }
```

### 9. [Url]
Validates URL format.
```csharp
[Url]
public string Website { get; set; }
```

### 10. [AllowEmptyStrings]
Allows empty strings for a required field.
```csharp
[Required(AllowEmptyStrings = true)]
public string MiddleName { get; set; }
```

### 11. [DataType]
Specifies the type of data (e.g., Date, Time, Currency, Password).
```csharp
[DataType(DataType.Date)]
public DateTime BirthDate { get; set; }
```

### 12. [Display]
Used for display name and description, helpful for error messages.
```csharp
[Display(Name = "Employee Name", Description = "Full name of the employee")]
public string Name { get; set; }
```

### 13. [ScaffoldColumn]
Indicates whether a field should be displayed in a scaffolded UI.
```csharp
[ScaffoldColumn(false)]
public string InternalCode { get; set; }
```

### 14. [Timestamp]
Used for concurrency checks.
```csharp
[Timestamp]
public byte[] RowVersion { get; set; }
```

### 15. [Key]
Marks a property as the primary key (usually for entities, not DTOs).
```csharp
[Key]
public int Id { get; set; }
```

### 16. [EnumDataType]
Validates that a value is a valid enum value.
```csharp
[EnumDataType(typeof(EmployeeType))]
public EmployeeType Type { get; set; }
```

### 17. [FileExtensions]
Validates file extensions for uploaded files.
```csharp
[FileExtensions(Extensions = "jpg,png,pdf")]
public string FileName { get; set; }
```

### 18. [CreditCard]
Validates credit card format.
```csharp
[CreditCard]
public string CardNumber { get; set; }
```

### 19. [Custom Validation]
You can create your own validation attribute by inheriting from ValidationAttribute.
```csharp
public class MyCustomValidationAttribute : ValidationAttribute
{
    public override bool IsValid(object value)
    {
        // Custom validation logic
        return true;
    }
}

public class MyDto
{
    [MyCustomValidation]
    public string CustomField { get; set; }
}
```

### Example DTO with Validations
```csharp
public class AddEmployeeDto
{
    [Required]
    [StringLength(100)]
    public string Name { get; set; }

    [EmailAddress]
    public string Email { get; set; }

    [Range(0, 1000000)]
    public decimal Salary { get; set; }

    [RegularExpression(@"^[0-9]{10}$")]
    public string Phone { get; set; }
}