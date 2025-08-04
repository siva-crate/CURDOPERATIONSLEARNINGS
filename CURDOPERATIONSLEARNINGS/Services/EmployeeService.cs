using CURDOPERATIONSLEARNINGS.Models.DTOs;
using CURDOPERATIONSLEARNINGS.Models.Entities;
using CURDOPERATIONSLEARNINGS.Repositories.RepoInterfaces;
using CURDOPERATIONSLEARNINGS.Services.ServiceInterfaces;

namespace CURDOPERATIONSLEARNINGS.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepo _repo;

        public EmployeeService(IEmployeeRepo repo) {
            this._repo=repo;
        }

        public Employee AddEmployee(AddEmployeeDto employeeDto)
        {
            var employee = new Employee 
            { Email = employeeDto.Email ,
              Name = employeeDto.Name ,
             DepartmentName = employeeDto.DepartmentName ,
             Phone = employeeDto.Phone ,
             Salary = employeeDto.Salary 
            
            };

            return _repo.CreateEmployee(employee);


        }

        public bool DeleteEmployee(int id)
        {
            return _repo.DeleteEmployeeById(id);
        }

        public Employee? GetEmployeeById(int id)
        {
            return _repo.GetEmployeeById(id);
        }

        public List<Employee> GetEmployees()
        {
           return _repo.GetEmployees();
        }

        public Employee? UpdateEmployee(UpdateEmployeeDto employeeDto, int id)
        {
            var employee = new Employee
            {
                
                Email = employeeDto.Email,
                Name = employeeDto.Name,
                DepartmentName = employeeDto.DepartmentName,
                Phone = employeeDto.Phone,
                Salary = employeeDto.Salary

            };

            return _repo.UpdateEmployee(employee,id);
        }
    }
}
