using CURDOPERATIONSLEARNINGS.Models.DTOs;
using CURDOPERATIONSLEARNINGS.Models.Entities;
using CURDOPERATIONSLEARNINGS.Repositories.RepoInterfaces;
using CURDOPERATIONSLEARNINGS.Services.ServiceInterfaces;
using CURDOPERATIONSLEARNINGS.Utils.Mappers;
using System.Threading.Tasks;

namespace CURDOPERATIONSLEARNINGS.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepo _repo;

        public UserService(IUserRepo repo)
        {
            _repo = repo;
        }

        public async Task<UserResponseDto> AddUserAsync(AddUserDto userDto)
        {
            var user = UserMapper.ToEntity(userDto);
            var result = await _repo.CreateUserAsync(user);
            return UserMapper.ToDto(result);
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            return await _repo.DeleteUserByIdAsync(id);
        }

        public async Task<UserResponseDto?> GetUserByIdAsync(int id)
        {
            var user = await _repo.GetUserByIdAsync(id);
            return UserMapper.ToDto(user);
        }

        public async Task<IEnumerable<UserResponseDto>> GetUsersAsync()
        {
            var users = await _repo.GetUsersAsync();
            return users.Select(UserMapper.ToDto).ToList();
        }

        public async Task<List<UserResponseDto>> GetUsersByName(string userName)
        {
            var users = await _repo.GetUsersByName(userName);
            return users.Select(UserMapper.ToDto).ToList();
        }

        public async Task<IEnumerable<UserResponseDto>> SearchUsersAsync(string? firstName, string? lastName, string? userName, string? email, string? phoneNumber, decimal? salary, DateTime? dob, JobRole? role)
        {
            var users = await _repo.SearchUsersAsync(firstName, lastName, userName, email, phoneNumber, salary, dob, role);
            return users.Select(UserMapper.ToDto).ToList();
        }

        public async Task<UserResponseDto?> UpdateUserAsync(UpdateUserDto userDto, int id)
        {
            var user = UserMapper.ToEntity(userDto);
            var result = await _repo.UpdateUserAsync(user, id);
            return UserMapper.ToDto(result);
        }
    }
}
