using CURDOPERATIONSLEARNINGS.Models.DTOs;
using CURDOPERATIONSLEARNINGS.Services.ServiceInterfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace CURDOPERATIONSLEARNINGS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _service;

        public UserController(IUserService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserResponseDto>>> GetAllUsersAsync()
        {
            var users = await _service.GetUsersAsync();
            return Ok(users);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<UserResponseDto>> GetUserByIdAsync([Range(1, 1000, ErrorMessage = "Id must be between 1 and 1000.")]  int id)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = await _service.GetUserByIdAsync(id);
            if (user is null)
                return NotFound();
            return Ok(user);
        }

        [HttpPost]
        public async Task<ActionResult<UserResponseDto>> AddUserAsync([FromBody] AddUserDto addUserDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var user = await _service.AddUserAsync(addUserDto);
            return CreatedAtAction(nameof(GetUserByIdAsync), new { id = user.UserId }, user);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<UserResponseDto>> UpdateUserAsync([FromBody] UpdateUserDto updateUserDto, [Range(1, 1000, ErrorMessage = "Id must be between 1 and 1000.")] int id)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var user = await _service.UpdateUserAsync(updateUserDto, id);
            if (user is null)
                return NotFound();
            return Ok(user);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteUserAsync([Range(1, 1000, ErrorMessage = "Id must be between 1 and 1000.")]  int id)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var isDeleted = await _service.DeleteUserAsync(id);
            if (isDeleted)
                return Ok();
            return NotFound();
        }

        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<UserResponseDto>>> SearchUsersAsync(
            [FromQuery][StringLength(50, MinimumLength = 3, ErrorMessage = "Name must be between 3 and 50 characters.")] string? firstName,
            [FromQuery][Required(ErrorMessage = "Last name is required.")] string? lastName,
            [FromQuery][RegularExpression(@"^[a-zA-Z0-9_]{5,20}$", ErrorMessage = "Username must be 5-20 characters, alphanumeric with underscores.")] string? userName,
            [FromQuery][EmailAddress(ErrorMessage = "Invalid email format.")] string? email,
            [FromQuery][Phone(ErrorMessage = "Invalid phone number format.")] string? phoneNumber,
            [FromQuery][Range(10000, 1000000, ErrorMessage = "Salary must be between ₹10,000 and ₹10,00,000.")] decimal? salary,
            [FromQuery][DataType(DataType.Date)] DateTime? dob,
            [FromQuery][EnumDataType(typeof(JobRole), ErrorMessage = "Invalid job role")] JobRole? role)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var users = await _service.SearchUsersAsync(firstName, lastName, userName, email, phoneNumber, salary, dob, role);
            return Ok(users);
        }
    }
}
