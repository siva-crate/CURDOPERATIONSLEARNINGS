namespace CURDOPERATIONSLEARNINGS.Models.DTOs
{
    public abstract class BaseEmployeeDTO
    {
        public required string Name { get; set; }

        public string DepartmentName { get; set; }

        public required string Email { get; set; }

        public string? Phone { get; set; }

        public decimal Salary { get; set; }
    }
}
