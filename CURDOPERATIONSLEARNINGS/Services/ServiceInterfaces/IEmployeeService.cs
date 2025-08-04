using CURDOPERATIONSLEARNINGS.Models.DTOs;
using CURDOPERATIONSLEARNINGS.Models.Entities;
using System.Threading.Tasks;

namespace CURDOPERATIONSLEARNINGS.Services.ServiceInterfaces
{
    public interface IEmployeeService
    {
        Task<IEnumerable<EmployeeResponseDto>> GetEmployeesAsync();

        Task<EmployeeResponseDto?> GetEmployeeByIdAsync(int id);

        Task<EmployeeResponseDto> AddEmployeeAsync(AddEmployeeDto employeeDto);

        Task<EmployeeResponseDto?> UpdateEmployeeAsync(UpdateEmployeeDto employeeDto, int id);

        Task<bool> DeleteEmployeeAsync(int id);

        Task<List<EmployeeResponseDto>> GetEmployeesByName(string Name);
        // Unified search filter for Employee fields except Id
        Task<IEnumerable<EmployeeResponseDto>> SearchEmployeesAsync(string? name, string? departmentName, string? email, string? phone, decimal? salary);
    }
}
