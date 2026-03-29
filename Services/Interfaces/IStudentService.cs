using University.DTOs;
using University.Models;

namespace University.Services.Interfaces
{
    public interface IStudentService
    {
        public Task<bool?> UpdateStudentAsync(UpdateStudentDto dto, int DoctorId);
        public Task<IEnumerable<Student>> GetAllStudentsAsync(int adminId);
    }
}