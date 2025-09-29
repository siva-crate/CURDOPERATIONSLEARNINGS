using CURDOPERATIONSLEARNINGS.Filters;
using CURDOPERATIONSLEARNINGS.Models.DTOs;
using CURDOPERATIONSLEARNINGS.Services.ServiceInterfaces;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

namespace CURDOPERATIONSLEARNINGS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [BasicAuthentication]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _service;

        public StudentController(IStudentService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<StudentResponseDto>>> GetAllStudentsAsync()
        {
            var students = await _service.GetStudentsAsync();
            return Ok(students);
        }

        [HttpGet("{id:int}", Name = "GetStudentByIdAsync")]
        public async Task<ActionResult<StudentResponseDto>> GetStudentById([Range(1,1000,ErrorMessage ="Id must be between 1 and 1000.")] int id) // Action Name trims Async automatically
        {
            var student = await _service.GetStudentByIdAsync(id);
            if (student is null)
                return NotFound();
            return Ok(student);
        }

        [HttpPost]
        public async Task<ActionResult<StudentResponseDto>> AddStudentAsync([FromBody] AddStudentDto addStudentDto) // it is autovalidating using frombody
        {
            Console.WriteLine($" addStudentDto : {addStudentDto}");
            var student = await _service.AddStudentAsync(addStudentDto);

            return CreatedAtAction(nameof(GetStudentById), new { id = student.Id }, student);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<StudentResponseDto>> UpdateStudentAsync([FromBody] UpdateStudentDto updateStudentDto,[Range(1,1000,ErrorMessage ="Id must be between 1 and 1000")] int id) // 
        {
            var student = await _service.UpdateStudentAsync(updateStudentDto, id);
            if (student is null)
                return NotFound();
            return Ok(student);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteStudentAsync([Range(1, 1000, ErrorMessage = "Id must be between 1 and 1000.")] int id)
        {
            var isDeleted = await _service.DeleteStudentAsync(id);
            if (isDeleted)
                return Ok();
            return NotFound();
        }

        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<StudentResponseDto>>> SearchStudentsAsync(
            [FromQuery][StringLength(50,MinimumLength =3,ErrorMessage ="Name must be between 3 and 50")][RegularExpression(@"^[A-Za-z\s]+$", ErrorMessage = "Name must contain only alphabets.")] string? name,
            [FromQuery][RegularExpression(@"^[0-9]{2}[A-Z0-9]{4}[0-9]{4}$", ErrorMessage = "Roll number must be in JNTU K format (e.g., 20KQ1A1234).")] string? rollNum)
        {
            var students = await _service.SearchStudentsAsync(name, rollNum);
            return Ok(students);
        }
    }
}
