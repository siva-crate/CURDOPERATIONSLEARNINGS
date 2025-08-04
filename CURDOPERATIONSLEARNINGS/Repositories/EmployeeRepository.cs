using CURDOPERATIONSLEARNINGS.Data;
using CURDOPERATIONSLEARNINGS.Models.DTOs;
using CURDOPERATIONSLEARNINGS.Models.Entities;
using CURDOPERATIONSLEARNINGS.Repositories.RepoInterfaces;

namespace CURDOPERATIONSLEARNINGS.Repositories
{
    public class EmployeeRepository : IEmployeeRepo
    {
        private readonly EmployeeDbContext _context;

        public EmployeeRepository(EmployeeDbContext employeeDbContext)
        {
            this._context = employeeDbContext;
        }

        public Employee CreateEmployee(Employee addEmployee)
        {
            var employee=_context.Employees.Add(addEmployee);
            _context.SaveChanges();
            return employee.Entity;
        }

        public bool DeleteEmployeeById(int id)
        {
            var employee = _context.Employees.Find(id);
            if (employee != null)
            {
                _context.Employees.Remove(employee);
                _context.SaveChanges();
                return true;
            }
            return false;
        }

        public Employee? GetEmployeeById(int employeeId)
        {
           var employee = _context.Employees.Find(employeeId);
            if (employee != null)
            {
                return employee;
            }
            return null;
        }

        public IEnumerable<Employee> GetEmployees()
        {
           var employees = _context.Employees.ToList();
            return employees;
        }

        public Employee? UpdateEmployee(Employee updateEmployee, int id)
        {
            var employee = _context.Employees.Find(id);
            if (employee != null)
            {
                employee.Name=updateEmployee.Name;
                employee.Email=updateEmployee.Email;
                employee.Phone=updateEmployee.Phone;
                employee.Salary=updateEmployee.Salary;
                employee.DepartmentName=updateEmployee.DepartmentName;

                 //var updatedEmployee=_context.Employees.Update(employee); ( no need )
                _context.SaveChanges();
                return employee;
            }
            return null;
        }
    }
}
