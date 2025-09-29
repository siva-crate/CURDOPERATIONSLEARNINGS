using CURDOPERATIONSLEARNINGS.Models.DTOs;
using CURDOPERATIONSLEARNINGS.Models.Entities;

namespace CURDOPERATIONSLEARNINGS.Utils.Mappers
{
    public static class StudentMapper
    {
        public static Student ToEntity(BaseStudentDTO dto)
        {
            if (dto is null)
                throw new ArgumentNullException(nameof(dto));
            return new Student
            {
                Name = dto.Name,
                RollNum = dto.RollNum
            };
        }

        public static StudentResponseDto ToDto(Student student)
        {
            if (student is null)
                return null;
            return new StudentResponseDto
            {
                Id = student.Id,
                Name = student.Name,
                RollNum = student.RollNum
            };
        }
    }
}
