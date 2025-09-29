using CURDOPERATIONSLEARNINGS.Models.DTOs;
using CURDOPERATIONSLEARNINGS.Models.Entities;
using System.Threading.Tasks;

namespace CURDOPERATIONSLEARNINGS.Services.ServiceInterfaces
{
    public interface IUserService
    {
        Task<IEnumerable<UserResponseDto>> GetUsersAsync();
        Task<UserResponseDto?> GetUserByIdAsync(int id);
        Task<UserResponseDto> AddUserAsync(AddUserDto userDto);
        Task<UserResponseDto?> UpdateUserAsync(UpdateUserDto userDto, int id);
        Task<bool> DeleteUserAsync(int id);
        Task<List<UserResponseDto>> GetUsersByName(string userName);
        Task<IEnumerable<UserResponseDto>> SearchUsersAsync(string? firstName, string? lastName, string? userName, string? email, string? phoneNumber, decimal? salary, DateTime? dob, JobRole? role);
    }
}
