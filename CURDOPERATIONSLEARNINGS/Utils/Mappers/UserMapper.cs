using CURDOPERATIONSLEARNINGS.Models.DTOs;
using CURDOPERATIONSLEARNINGS.Models.Entities;

namespace CURDOPERATIONSLEARNINGS.Utils.Mappers
{
    public static class UserMapper
    {
        public static User ToEntity(BaseUserDTO dto)
        {
            if (dto is null)
                throw new ArgumentNullException(nameof(dto));
            return new User
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                UserName = dto.UserName,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                Password = dto.Password,
                ConfirmPassword = dto.ConfirmPassword,
                Age = dto.Age,
                Salary = dto.Salary,
                Website = dto.Website,
                DOB = dto.DOB,
                Role = dto.Role,
                CustomField = dto.CustomField
            };
        }

        public static UserResponseDto ToDto(User user)
        {
            if (user is null)
                return null;
            return new UserResponseDto
            {
                UserId = user.UserId,
                FirstName = user.FirstName,
                LastName = user.LastName,
                UserName = user.UserName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Password = user.Password,
                ConfirmPassword = user.ConfirmPassword,
                Age = user.Age,
                Salary = user.Salary,
                Website = user.Website,
                DOB = user.DOB,
                Role = user.Role,
                CustomField = user.CustomField
            };
        }
    }
}
