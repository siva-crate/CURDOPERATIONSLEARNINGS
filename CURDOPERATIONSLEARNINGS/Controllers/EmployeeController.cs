using CURDOPERATIONSLEARNINGS.Models.DTOs;
using CURDOPERATIONSLEARNINGS.Services.ServiceInterfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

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

        //[HttpGet]
        //public async Task<ActionResult<IEnumerable<EmployeeResponseDto>>> GetAllEmployeesAsync()
        //{
        //    var employees = await _service.GetEmployeesAsync();
        //    return Ok(employees);
        //}

        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<EmployeeResponseDto>>> SearchEmployeesAsync(
            [FromQuery] string? name,
            [FromQuery] string? departmentName,
            [FromQuery] string? email,
            [FromQuery] string? phone,
            [FromQuery] decimal? salary)
        {
            var employees = await _service.SearchEmployeesAsync(name, departmentName, email, phone, salary);
            return Ok(employees);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<EmployeeResponseDto>>> GetAllEmployeeesByNameAsync(string? Name)
        {
            
            if (Name != null)
            {
                var emps = await _service.GetEmployeesByName(Name);
                return Ok(emps);

            }
            var employees = await _service.GetEmployeesAsync();
            return Ok(employees);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<EmployeeResponseDto>> GetEmployeeByIdAsync([FromRoute] int id)
        {
            var employee = await _service.GetEmployeeByIdAsync(id);
            if (employee is null)
            {
                return NotFound();
            }
            return Ok(employee);
        }

        [HttpPost]
        public async Task<ActionResult<EmployeeResponseDto>> AddEmployeeAsync([FromBody] AddEmployeeDto addEmployeeDto)
        {
            var employee = await _service.AddEmployeeAsync(addEmployeeDto);
            return CreatedAtAction(nameof(GetEmployeeByIdAsync), new { id = employee.Id }, employee);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<EmployeeResponseDto>> UpdateEmployeeAsync([FromBody] UpdateEmployeeDto updateEmployeeDto, int id)
        {
            var employee = await _service.UpdateEmployeeAsync(updateEmployeeDto, id);
            if (employee is null)
            {
                return NotFound();
            }
            return Ok(employee);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteEmployeeAsync(int id)
        {
            var isDeleted = await _service.DeleteEmployeeAsync(id);
            if (isDeleted)
            {
                return Ok();
            }
            return NotFound();
        }
    }
}
