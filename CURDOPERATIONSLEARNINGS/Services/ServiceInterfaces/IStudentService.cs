using CURDOPERATIONSLEARNINGS.Models.DTOs;
using CURDOPERATIONSLEARNINGS.Models.Entities;
using System.Threading.Tasks;

namespace CURDOPERATIONSLEARNINGS.Services.ServiceInterfaces
{
    public interface IStudentService
    {
        Task<IEnumerable<StudentResponseDto>> GetStudentsAsync();
        Task<StudentResponseDto?> GetStudentByIdAsync(int id);
        Task<StudentResponseDto> AddStudentAsync(AddStudentDto studentDto);
        Task<StudentResponseDto?> UpdateStudentAsync(UpdateStudentDto studentDto, int id);
        Task<bool> DeleteStudentAsync(int id);
        Task<List<StudentResponseDto>> GetStudentsByName(string name);
        Task<IEnumerable<StudentResponseDto>> SearchStudentsAsync(string? name, string? rollNum);
    }
}
