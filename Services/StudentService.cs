using Microsoft.EntityFrameworkCore;
using University.Data;
using University.DTOs;
using University.Models;
using University.Services.Interfaces;

namespace University.Services
{
    public class StudentService(
        AppDbContext context,
        ILogger<StudentService> logger
    ) : IStudentService
    {
        public async Task<bool?> UpdateStudentAsync(UpdateStudentDto dto, int DoctorId)
        {
            try
            {
                var doctor = await context.Doctors
                .Include(d => d.DepartmentId)
                .FirstOrDefaultAsync(
                    d => d.Id == DoctorId
                    && d.DepartmentId == dto.DepartmentId
                ) ?? throw new Exception("Doctor not found or not in same department");
                var department = await context.Departments
                .Include(d => d.MinPersentage)
                .FirstOrDefaultAsync(
                    d => d.Id == dto.DepartmentId
                    ) ?? throw new Exception("Departmet not found");

                var student = await context.Students
                .Include(s => s.Id)
                .FirstOrDefaultAsync(
                    d => d.PhoneNumber == dto.PhoneNumber
                ) ?? throw new Exception("Student phone number not found");

                student.FirstName = dto.FirstName;
                student.LastName = dto.LastName;
                student.PhoneNumber = dto.PhoneNumber;
                student.DepartmentId = dto.DepartmentId;
                student.CurrentSemester = dto.CurrentSemester;
                student.IsActive = dto.IsActive;
                await context.SaveChangesAsync();
                return true;
            }
            catch (System.Exception)
            {
                logger.LogWarning("cann't update new student");
                throw;
            }
        }
    
        public async Task<IEnumerable<Student>> GetAllStudentsAsync(int adminId)
        {
            try
            {
                if(!await context.Admins.AnyAsync(a => a.Id == adminId))
                {
                    throw new Exception("admin not found");
                }
                return await context.Students.ToListAsync();
            }
            catch (System.Exception)
            {
                logger.LogWarning("admin un able to get all students");
                throw;
            }
        }
    }
}