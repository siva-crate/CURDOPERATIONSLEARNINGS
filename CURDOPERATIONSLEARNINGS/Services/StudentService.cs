using CURDOPERATIONSLEARNINGS.Models.DTOs;
using CURDOPERATIONSLEARNINGS.Models.Entities;
using CURDOPERATIONSLEARNINGS.Repositories.RepoInterfaces;
using CURDOPERATIONSLEARNINGS.Services.ServiceInterfaces;
using CURDOPERATIONSLEARNINGS.Utils.Mappers;
using System.Threading.Tasks;

namespace CURDOPERATIONSLEARNINGS.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepo _repo;

        public StudentService(IStudentRepo repo)
        {
            _repo = repo;
        }

        public async Task<StudentResponseDto> AddStudentAsync(AddStudentDto studentDto)
        {
            var student = StudentMapper.ToEntity(studentDto);
            var result = await _repo.CreateStudentAsync(student);
            return StudentMapper.ToDto(result);
        }

        public async Task<bool> DeleteStudentAsync(int id)
        {
            return await _repo.DeleteStudentByIdAsync(id);
        }

        public async Task<StudentResponseDto?> GetStudentByIdAsync(int id)
        {
            var student = await _repo.GetStudentByIdAsync(id);
            return StudentMapper.ToDto(student);
        }

        public async Task<IEnumerable<StudentResponseDto>> GetStudentsAsync()
        {
            var students = await _repo.GetStudentsAsync();
            return students.Select(StudentMapper.ToDto).ToList();
        }

        public async Task<List<StudentResponseDto>> GetStudentsByName(string name)
        {
            var students = await _repo.GetStudentsByName(name);
            return students.Select(StudentMapper.ToDto).ToList();
        }

        public async Task<IEnumerable<StudentResponseDto>> SearchStudentsAsync(string? name, string? rollNum)
        {
            var students = await _repo.SearchStudentsAsync(name, rollNum);
            return students.Select(StudentMapper.ToDto).ToList();
        }

        public async Task<StudentResponseDto?> UpdateStudentAsync(UpdateStudentDto studentDto, int id)
        {
            var student = StudentMapper.ToEntity(studentDto);
            var result = await _repo.UpdateStudentAsync(student, id);
            return StudentMapper.ToDto(result);
        }
    }
}
