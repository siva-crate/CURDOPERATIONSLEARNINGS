using CURDOPERATIONSLEARNINGS.Data;
using CURDOPERATIONSLEARNINGS.Models.Entities;
using CURDOPERATIONSLEARNINGS.Repositories.RepoInterfaces;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace CURDOPERATIONSLEARNINGS.Repositories
{
    public class UserRepository : IUserRepo
    {
        private readonly EmployeeDbContext _context;

        public UserRepository(EmployeeDbContext context)
        {
            _context = context;
        }

        public async Task<User> CreateUserAsync(User addUser)
        {
            var user = await _context.Users.AddAsync(addUser);
            await _context.SaveChangesAsync();
            return user.Entity;
        }

        public async Task<bool> DeleteUserByIdAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<User?> GetUserByIdAsync(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            return user;
        }

        public async Task<IEnumerable<User>> GetUsersAsync()
        {
            var users = await _context.Users.ToListAsync();
            return users;
        }

        public async Task<IEnumerable<User>> GetUsersByName(string userName)
        {
            var users = await _context.Users
                .AsNoTracking()
                .Where(u => u.UserName == userName)
                .ToListAsync();
            return users;
        }

        public async Task<IEnumerable<User>> SearchUsersAsync(string? firstName, string? lastName, string? userName, string? email, string? phoneNumber, decimal? salary, DateTime? dob, JobRole? role)
        {
            var query = _context.Users.AsQueryable();
            if (!string.IsNullOrWhiteSpace(firstName))
                query = query.Where(u => u.FirstName == firstName);
            if (!string.IsNullOrWhiteSpace(lastName))
                query = query.Where(u => u.LastName == lastName);
            if (!string.IsNullOrWhiteSpace(userName))
                query = query.Where(u => u.UserName == userName);
            if (!string.IsNullOrWhiteSpace(email))
                query = query.Where(u => u.Email == email);
            if (!string.IsNullOrWhiteSpace(phoneNumber))
                query = query.Where(u => u.PhoneNumber == phoneNumber);
            if (salary.HasValue)
                query = query.Where(u => u.Salary == salary.Value);
            if (dob.HasValue)
                query = query.Where(u => u.DOB == dob.Value);
            if (role.HasValue)
                query = query.Where(u => u.Role == role.Value);
            return await query.ToListAsync();
        }

        public async Task<User?> UpdateUserAsync(User updateUser, int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                user.FirstName = updateUser.FirstName;
                user.LastName = updateUser.LastName;
                user.UserName = updateUser.UserName;
                user.Email = updateUser.Email;
                user.PhoneNumber = updateUser.PhoneNumber;
                user.Password = updateUser.Password;
                user.ConfirmPassword = updateUser.ConfirmPassword;
                user.Age = updateUser.Age;
                user.Salary = updateUser.Salary;
                user.Website = updateUser.Website;
                user.DOB = updateUser.DOB;
                user.Role = updateUser.Role;
                user.CustomField = updateUser.CustomField;
                await _context.SaveChangesAsync();
                return user;
            }
            return null;
        }
    }
}
