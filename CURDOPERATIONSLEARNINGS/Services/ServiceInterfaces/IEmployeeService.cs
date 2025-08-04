using CURDOPERATIONSLEARNINGS.Models.DTOs;
using CURDOPERATIONSLEARNINGS.Models.Entities;

namespace CURDOPERATIONSLEARNINGS.Services.ServiceInterfaces
{
    public interface IEmployeeService
    {
        public List<Employee> GetEmployees();

        public Employee? GetEmployeeById(int id);

        public Employee AddEmployee(AddEmployeeDto employeeDto);

        public Employee? UpdateEmployee(UpdateEmployeeDto employeeDto,int id);

        public bool DeleteEmployee(int id);
    }
}
