using CURDOPERATIONSLEARNINGS.Data;
using CURDOPERATIONSLEARNINGS.Models.DTOs;
using CURDOPERATIONSLEARNINGS.Models.Entities;
using CURDOPERATIONSLEARNINGS.Repositories.RepoInterfaces;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace CURDOPERATIONSLEARNINGS.Repositories
{
    public class EmployeeRepository : IEmployeeRepo
    {
        private readonly EmployeeDbContext _context;

        public EmployeeRepository(EmployeeDbContext employeeDbContext)
        {
            this._context = employeeDbContext;
        }

        public async Task<Employee> CreateEmployeeAsync(Employee addEmployee)
        {
            var employee = await _context.Employees.AddAsync(addEmployee);
            await _context.SaveChangesAsync();
            return employee.Entity;
        }

        public async Task<bool> DeleteEmployeeByIdAsync(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee != null)
            {
                _context.Employees.Remove(employee);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<Employee?> GetEmployeeByIdAsync(int employeeId)
        {
            var employee = await _context.Employees.FindAsync(employeeId);
            return employee;
        }

        public async Task<IEnumerable<Employee>> GetEmployeesAsync()
        {
            var employees = await _context.Employees.ToListAsync();
            return employees;
        }

        public async Task<IEnumerable<Employee>> GetEmployeesByName(string employeeName)
        {
            var employees = await _context.Employees
                .AsNoTracking()
                .Where(e => e.Name == employeeName)
                .ToListAsync();
            return employees;
        }

        // Unified search filter for Employee fields except Id
        public async Task<IEnumerable<Employee>> SearchEmployeesAsync(string? name, string? departmentName, string? email, string? phone, decimal? salary)
        {
            var query = _context.Employees.AsQueryable();
            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(e => e.Name == name);
            if (!string.IsNullOrWhiteSpace(departmentName))
                query = query.Where(e => e.DepartmentName == departmentName);
            if (!string.IsNullOrWhiteSpace(email))
                query = query.Where(e => e.Email == email);
            if (!string.IsNullOrWhiteSpace(phone))
                query = query.Where(e => e.Phone == phone);
            if (salary.HasValue)
                query = query.Where(e => e.Salary == salary.Value);
            return await query.ToListAsync();
        }

        public async Task<Employee?> UpdateEmployeeAsync(Employee updateEmployee, int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee != null)
            {
                employee.Name = updateEmployee.Name;
                employee.Email = updateEmployee.Email;
                employee.Phone = updateEmployee.Phone;
                employee.Salary = updateEmployee.Salary;
                employee.DepartmentName = updateEmployee.DepartmentName;

                await _context.SaveChangesAsync();
                return employee;
            }
            return null;
        }
    }
}
