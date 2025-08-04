using CURDOPERATIONSLEARNINGS.Data;
using CURDOPERATIONSLEARNINGS.Models.DTOs;
using CURDOPERATIONSLEARNINGS.Models.Entities;
using CURDOPERATIONSLEARNINGS.Services.ServiceInterfaces;
using Microsoft.AspNetCore.Mvc;

namespace CURDOPERATIONSLEARNINGS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : Controller    
    {
        
        private readonly IEmployeeService _service;

        public EmployeeController(IEmployeeService service) {
            this._service=service;
        }

        [HttpGet]
        public ActionResult<IEnumerable<EmployeeResponseDto>> GetAllEmployees()
        {
            var employees= _service.GetEmployees();
            
            return Ok(employees);
        }

        [HttpGet("{id:int")]
        public ActionResult<EmployeeResponseDto> GetEmployeeById(int id)
        {
            var employee=_service.GetEmployeeById(id);

            if (employee is null)
            {
                return NotFound();
            }
            return Ok(employee);
        }

        [HttpPost]
        public ActionResult<EmployeeResponseDto> AddEmployee([FromBody]  AddEmployeeDto addEmployeeDto)
        {
            
           var employee= _service.AddEmployee(addEmployeeDto);

            return Ok(employee);

        }

        [HttpPut("{id:int")]
        public ActionResult<EmployeeResponseDto> updateEmployee([FromBody]  UpdateEmployeeDto updateEmployeeDto, int id)
        {
           
            var employee = _service.UpdateEmployee(updateEmployeeDto,id);
            if(employee is null)
            {
                return NotFound();
            }
            return Ok(employee);
        }


        [HttpDelete("{id:int")]
        public IActionResult DeleteEmployee(int id)
        {
            var isDeleted =_service.DeleteEmployee(id);

            if (isDeleted)
            {
                return Ok();
            }
            
            return NotFound();
        }


    }


}
