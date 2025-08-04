using CURDOPERATIONSLEARNINGS.Models.DTOs;
using CURDOPERATIONSLEARNINGS.Models.Entities;

namespace CURDOPERATIONSLEARNINGS.Repositories.RepoInterfaces
{
    public interface IEmployeeRepo
    {
        // use IEnumerable for readonly instead of List
        public IEnumerable<Employee> GetEmployees();

        public Employee? GetEmployeeById(int employeeId);

        public Employee? UpdateEmployee(Employee updateEmployee,int id);

        public Employee CreateEmployee(Employee addEmployee);

        public bool DeleteEmployeeById(int id);
    }
}
