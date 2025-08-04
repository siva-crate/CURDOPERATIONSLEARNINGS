using CURDOPERATIONSLEARNINGS.Models.DTOs;
using CURDOPERATIONSLEARNINGS.Models.Entities;

namespace CURDOPERATIONSLEARNINGS.Services.ServiceInterfaces
{
    public interface IEmployeeService
    {
        public IEnumerable<EmployeeResponseDto> GetEmployees();

        public EmployeeResponseDto? GetEmployeeById(int id);

        public EmployeeResponseDto AddEmployee(AddEmployeeDto employeeDto);

        public EmployeeResponseDto? UpdateEmployee(UpdateEmployeeDto employeeDto,int id);

        public bool DeleteEmployee(int id);
    }
}
