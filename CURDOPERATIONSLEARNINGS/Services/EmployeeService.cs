using CURDOPERATIONSLEARNINGS.Models.DTOs;
using CURDOPERATIONSLEARNINGS.Models.Entities;
using CURDOPERATIONSLEARNINGS.Repositories.RepoInterfaces;
using CURDOPERATIONSLEARNINGS.Services.ServiceInterfaces;
using CURDOPERATIONSLEARNINGS.Utils.Mappers;
using System.Threading.Tasks;

namespace CURDOPERATIONSLEARNINGS.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepo _repo;

        public EmployeeService(IEmployeeRepo repo) {
            this._repo=repo;
        }

        public async Task<EmployeeResponseDto> AddEmployeeAsync(AddEmployeeDto employeeDto)
        {
            var employee = EmployeeMapper.ToEntity(employeeDto);
            var emp_resp = await _repo.CreateEmployeeAsync(employee);
            var emp_resp_dto = EmployeeMapper.ToDto(emp_resp);
            return emp_resp_dto;
        }

        public async Task<bool> DeleteEmployeeAsync(int id)
        {
            return await _repo.DeleteEmployeeByIdAsync(id);
        }

        public async Task<EmployeeResponseDto?> GetEmployeeByIdAsync(int id)
        {
            var employee = await _repo.GetEmployeeByIdAsync(id);
            var emp_dto = EmployeeMapper.ToDto(employee);
            return emp_dto;
        }

        public async Task<IEnumerable<EmployeeResponseDto>> GetEmployeesAsync()
        {
            var employees_resp = await _repo.GetEmployeesAsync();
            if (employees_resp == null || !employees_resp.Any()) {
                return new List<EmployeeResponseDto>();
            }
            return employees_resp.Select(EmployeeMapper.ToDto).ToList();
        }

        public async Task<List<EmployeeResponseDto>> GetEmployeesByName(string Name)
        {
            var employees_resp = await _repo.GetEmployeesByName(Name);
            return employees_resp.Select(EmployeeMapper.ToDto).ToList();
        }

        public async Task<IEnumerable<EmployeeResponseDto>> SearchEmployeesAsync(string? name, string? departmentName, string? email, string? phone, decimal? salary)
        {
            var employees = await _repo.SearchEmployeesAsync(name, departmentName, email, phone, salary);
            return employees.Select(EmployeeMapper.ToDto).ToList();
        }

        public async Task<EmployeeResponseDto?> UpdateEmployeeAsync(UpdateEmployeeDto employeeDto, int id)
        {
            var employee = EmployeeMapper.ToEntity(employeeDto);
            var emp_resp = await _repo.UpdateEmployeeAsync(employee, id);
            if (emp_resp != null)
            {
                var emp_resp_dto = EmployeeMapper.ToDto(emp_resp);
                return emp_resp_dto;
            }
            return null;
        }
    }
}
