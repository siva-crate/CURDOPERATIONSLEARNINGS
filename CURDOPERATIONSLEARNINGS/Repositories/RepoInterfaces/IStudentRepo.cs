using CURDOPERATIONSLEARNINGS.Models.DTOs;
using CURDOPERATIONSLEARNINGS.Models.Entities;
using System.Threading.Tasks;

namespace CURDOPERATIONSLEARNINGS.Repositories.RepoInterfaces
{
    public interface IStudentRepo
    {
        Task<IEnumerable<Student>> GetStudentsAsync();
        Task<Student?> GetStudentByIdAsync(int studentId);
        Task<Student?> UpdateStudentAsync(Student updateStudent, int id);
        Task<Student> CreateStudentAsync(Student addStudent);
        Task<IEnumerable<Student>> GetStudentsByName(string studentName);
        Task<bool> DeleteStudentByIdAsync(int id);
        // Unified search filter for Student fields except Id
        Task<IEnumerable<Student>> SearchStudentsAsync(string? name, string? rollNum);
    }

    public interface IUserRepo
    {
        Task<IEnumerable<User>> GetUsersAsync();
        Task<User?> GetUserByIdAsync(int userId);
        Task<User?> UpdateUserAsync(User updateUser, int id);
        Task<User> CreateUserAsync(User addUser);
        Task<IEnumerable<User>> GetUsersByName(string userName);
        Task<bool> DeleteUserByIdAsync(int id);
        // Unified search filter for User fields except Id
        Task<IEnumerable<User>> SearchUsersAsync(string? firstName, string? lastName, string? userName, string? email, string? phoneNumber, decimal? salary, DateTime? dob, JobRole? role);
    }
}
