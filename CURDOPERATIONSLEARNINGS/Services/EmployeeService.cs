using CURDOPERATIONSLEARNINGS.Models.DTOs;
using CURDOPERATIONSLEARNINGS.Models.Entities;
using CURDOPERATIONSLEARNINGS.Repositories.RepoInterfaces;
using CURDOPERATIONSLEARNINGS.Services.ServiceInterfaces;
using CURDOPERATIONSLEARNINGS.Utils.Mappers;

namespace CURDOPERATIONSLEARNINGS.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepo _repo;

        public EmployeeService(IEmployeeRepo repo) {
            this._repo=repo;
        }

        public EmployeeResponseDto AddEmployee(AddEmployeeDto employeeDto)
        {
            var employee = EmployeeMapper.ToEntity(employeeDto);

            var emp_resp = _repo.CreateEmployee(employee);

            var emp_resp_dto =EmployeeMapper.ToDto(emp_resp);

            return emp_resp_dto;


        }

        public bool DeleteEmployee(int id)
        {
            return _repo.DeleteEmployeeById(id);
        }

        public EmployeeResponseDto? GetEmployeeById(int id)
        {
            var employee = _repo.GetEmployeeById(id);
            var emp_dto = EmployeeMapper.ToDto(employee);
            return emp_dto;
        }

        public IEnumerable<EmployeeResponseDto> GetEmployees()
        {
            List<EmployeeResponseDto> employees = new List<EmployeeResponseDto>();

            var employees_resp = _repo.GetEmployees();

            if (employees_resp == null || employees_resp.Count() ==0 ) {
                Console.WriteLine("ENTERED");
                return new List<EmployeeResponseDto>();
            }
           //foreach (var emp in employees_resp)
           // {
           //     employees.Add(EmployeeMapper.ToDto(emp));
           // }
           return employees_resp.Select(EmployeeMapper.ToDto).ToList();
            

        }

        public EmployeeResponseDto? UpdateEmployee(UpdateEmployeeDto employeeDto, int id)
        {
            var employee = EmployeeMapper.ToEntity(employeeDto);

            var emp_resp = _repo.UpdateEmployee(employee, id);

            if (emp_resp != null)
            {
                var emp_resp_dto = EmployeeMapper.ToDto(emp_resp);
                return emp_resp_dto;
            }

            return null;
        }
    }
}
