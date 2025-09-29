using CURDOPERATIONSLEARNINGS.Data;
using CURDOPERATIONSLEARNINGS.Models.Entities;
using CURDOPERATIONSLEARNINGS.Repositories.RepoInterfaces;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace CURDOPERATIONSLEARNINGS.Repositories
{
    public class StudentRepository : IStudentRepo
    {
        private readonly EmployeeDbContext _context;

        public StudentRepository(EmployeeDbContext context)
        {
            _context = context;
        }

        public async Task<Student> CreateStudentAsync(Student addStudent)
        {
            var student = await _context.Students.AddAsync(addStudent);
            await _context.SaveChangesAsync();
            return student.Entity;
        }

        public async Task<bool> DeleteStudentByIdAsync(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student != null)
            {
                _context.Students.Remove(student);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<Student?> GetStudentByIdAsync(int studentId)
        {
            var student = await _context.Students.FindAsync(studentId);
            return student;
        }

        public async Task<IEnumerable<Student>> GetStudentsAsync()
        {
            var students = await _context.Students.ToListAsync();
            return students;
        }

        public async Task<IEnumerable<Student>> GetStudentsByName(string studentName)
        {
            var students = await _context.Students
                .AsNoTracking()
                .Where(s => s.Name == studentName)
                .ToListAsync();
            return students;
        }

        public async Task<IEnumerable<Student>> SearchStudentsAsync(string? name, string? rollNum)
        {
            var query = _context.Students.AsQueryable();
            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(s => s.Name == name);
            if (!string.IsNullOrWhiteSpace(rollNum))
                query = query.Where(s => s.RollNum == rollNum);
            return await query.ToListAsync();
        }

        public async Task<Student?> UpdateStudentAsync(Student updateStudent, int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student != null)
            {
                student.Name = updateStudent.Name;
                student.RollNum = updateStudent.RollNum;
                await _context.SaveChangesAsync();
                return student;
            }
            return null;
        }
    }
}
