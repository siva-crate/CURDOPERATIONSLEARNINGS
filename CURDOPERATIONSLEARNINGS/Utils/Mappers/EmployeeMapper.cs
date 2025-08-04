using CURDOPERATIONSLEARNINGS.Models.DTOs;
using CURDOPERATIONSLEARNINGS.Models.Entities;

namespace CURDOPERATIONSLEARNINGS.Utils.Mappers
{
    public static class EmployeeMapper
    {
        
        public static Employee ToEntity(BaseEmployeeDTO dto) 
        {
            if (dto is null)
            {
                throw new ArgumentNullException(nameof(dto));
            }
            var employee = new Employee
            {
                Name= dto.Name,
                Email= dto.Email,
                Phone= dto.Phone,
                Salary= dto.Salary,
                DepartmentName= dto.DepartmentName,

            };

            return employee;
        }

       

        public static EmployeeResponseDto ToDto(Employee employee) 
        { 
            if(employee is null)
            {
                return null;
            }
            var responseDto = new EmployeeResponseDto 
            {   Email= employee.Email, 
                Phone= employee.Phone, 
                Salary= employee.Salary, 
                DepartmentName= employee.DepartmentName,
                Id=employee.Id,
                Name=employee.Name};
            return responseDto;
         }




    }
}
