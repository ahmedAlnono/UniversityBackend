using Microsoft.EntityFrameworkCore;
using University.Data;
using University.DTOs;
using University.Models;
using University.Services.Interfaces;

namespace University.Services
{
    public class DoctorService(
        AppDbContext context,
        ILogger<DoctorService> logger
    ) : IDoctorService
    {
        public async Task<IEnumerable<Doctor>?> GetAllDoctorsAsync(int adminId)
        {
            try
            {
                if (!await context.Admins.AnyAsync(a => a.Id == adminId))
                {
                    throw new Exception("you are not admin");
                }
                return await context.Doctors.ToListAsync();
            }
            catch (System.Exception)
            {
                logger.LogWarning("un able to get all doctors");
                throw;
            }
        }
        public async Task<DoctorDto?> GetDoctorsAsync(int doctorId)
        {
            try
            {
                var doctor = await context.Doctors
                .Include(d => d.Department)
                .FirstOrDefaultAsync(d => d.Id == doctorId)
                ?? throw new Exception("Doctor not found");
                return new DoctorDto
                {
                    Id = doctor.Id,
                    FirstName = doctor.FirstName,
                    LastName = doctor.LastName,
                    Email = doctor.Email,
                    PhoneNumber = doctor.PhoneNumber,
                    IsActive = doctor.IsActive,
                    EmployeeNumber = doctor.EmployeeNumber,
                    HireDate = doctor.HireDate,
                    Qualification = doctor.Qualification,
                    Specialization = doctor.Specialization,
                    DepartmentId = doctor.DepartmentId,
                    Office = doctor.Office,
                    OfficeHours = doctor.OfficeHours,
                    IsHeadOfDepartment = doctor.IsHeadOfDepartment,
                    DepartmentName = doctor.Department != null ? doctor.Department.Name : "Unknown"
                };
            }
            catch (System.Exception)
            {

                throw;
            }
        }

        public async Task<DoctorDashBoardStatistics?> GetDoctorDashBoardStatisticsAsync(int doctorId)
        {
            try
            {
                var doctor = await context.Doctors
                .Include(d => d.Department)
                .FirstOrDefaultAsync(d => d.Id == doctorId)
                ?? throw new Exception("Doctor not found");
                var courses = await context.Courses
                .Where(c => c.DoctorId == doctorId && c.IsActive)
                .Select(c => new CourseDto
                {
                    Id = c.Id,
                    Title = c.Title,
                    Description = c.Description,
                    Code = c.Code,
                    Credits = c.Credits,
                    MaxStudents = c.MaxStudents,
                    EnrolledStudents = c.EnrolledStudents,
                    Semester = c.Semester,
                    AcademicYear = c.AcademicYear,
                    IsActive = c.IsActive
                }).ToListAsync();
                var TotalStudents = 0;
                for (int i = 0; i < courses.Count; i++)
                {
                    if (courses[i].EnrolledStudents > 0)
                    {
                        TotalStudents += courses[i].EnrolledStudents;
                    }
                }
                var examsCount = await context.Exams
                .Where(e => e.DoctorId == doctorId)
                .CountAsync();

                var studentsCount = await context.Enrollments
                .Include(e => e.Course)
                .Where(e => e.Course != null && e.Course.DoctorId == doctorId)
                .CountAsync();
                return new DoctorDashBoardStatistics
                {
                    TotalStudent = studentsCount,
                    TotalCourses = courses.Count,
                    Courses = courses,
                    UpcommingExams = examsCount,
                    Department = doctor.Department != null ? doctor.Department.Name : "Unknown",
                };
            }
            catch (System.Exception)
            {
                logger.LogWarning("Fail to get doct Dashboar statistics for doctor {doctorId}",doctorId);
                throw;
            }
        }
    }
}