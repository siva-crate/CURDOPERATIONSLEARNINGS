using CURDOPERATIONSLEARNINGS.Models.DTOs;
using CURDOPERATIONSLEARNINGS.Models.Entities;
using System.Threading.Tasks;

namespace CURDOPERATIONSLEARNINGS.Repositories.RepoInterfaces
{
    public interface IEmployeeRepo
    {
        // use IEnumerable for readonly instead of List
        Task<IEnumerable<Employee>> GetEmployeesAsync();

        Task<Employee?> GetEmployeeByIdAsync(int employeeId);

        Task<Employee?> UpdateEmployeeAsync(Employee updateEmployee, int id);

        Task<Employee> CreateEmployeeAsync(Employee addEmployee);

        Task<IEnumerable<Employee>> GetEmployeesByName(string employeeName);

        Task<bool> DeleteEmployeeByIdAsync(int id);
        // Unified search filter for Employee fields except Id
        Task<IEnumerable<Employee>> SearchEmployeesAsync(string? name, string? departmentName, string? email, string? phone, decimal? salary);
    }
}
