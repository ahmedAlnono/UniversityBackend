using Microsoft.EntityFrameworkCore;
using University.Data;
using University.DTOs;
using University.Models;
using University.Interfaces;
using System.Security.Authentication;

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
                logger.LogWarning("Fail to get doct Dashboar statistics for doctor {doctorId}", doctorId);
                throw;
            }
        }

        public async Task<bool?> CreateScheduleAsync(CreateScheduleDto dto, int headId)
        {
            try
            {
                if (!await context.Doctors
                .AnyAsync(d => d.Id == headId && d.IsHeadOfDepartment))
                    throw new Exception("you are not allowd to creat schedule");
                var course = await context.Courses
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == dto.CourseId)
                ?? throw new KeyNotFoundException("course not found");
                var schedule = new Schedule
                {
                    CourseId = dto.CourseId,
                    CourseCode = course.Code,
                    CourseName = course.Title,
                    DayOfWeek = dto.DayOfWeek,
                    StartTime = dto.StartTime,
                    EndTime = dto.EndTime,
                    RoomNumber = dto.RoomNumber,
                    Building = dto.Building,
                    ScheduleType = dto.ScheduleType ?? "Lecture,"
                };
                await context.Schedules.AddAsync(schedule);
                await context.SaveChangesAsync();
                return true;
            }
            catch (System.Exception)
            {
                return false;
                throw;
            }
        }


        public async Task<bool?> UpdateEnrollmentGradeAsync(UpdateEnrollmentGradeDto dto)
        {
            try
            {
                var enrollment = await context.Enrollments
                .FirstOrDefaultAsync(e => e.StudentId == dto.StudentId && e.CourseId == dto.CourseId)
                ?? throw new KeyNotFoundException("enrollment not found");
                enrollment.Grade = dto.Grade;
                enrollment.LetterGrade = dto.LetterGrade;
                enrollment.AttendancePercentage = dto.AttendancePercentage;
                enrollment.CompletionDate = DateTime.UtcNow;
                await context.SaveChangesAsync();
                return true;
            }
            catch (System.Exception)
            {
                logger.LogError("Fail to update student enrollment grade for student {id} and course {courseId}", dto.StudentId, dto.CourseId);
                return false;
            }
        }

        public async Task<IEnumerable<StudentsGradesDto>> GetStudentGradesAsync(int doctorId)
        {
            try
            {
                if (!await context.Doctors.AnyAsync(d => d.Id == doctorId))
                    throw new AuthenticationException("you are not authorize");
                return await (
                    from course in context.Courses
                    where course.DoctorId == doctorId && course.IsActive
                    join enrollment in context.Enrollments on course.Id equals enrollment.CourseId
                    join examResult in context.ExamResults on enrollment.Id equals examResult.EnrollmentId
                    select new StudentsGradesDto
                    {
                        ProgramName = course.Program != null ? course.Program.Name : "Unknown",
                        CourseTitle = course.Title,
                        CourseCode = course.Code,
                        CourseSemester = course.Semester,
                        EnrollmentsStatus = new EnrollmentDto
                        {
                            AttendancePercentage = enrollment.AttendancePercentage,
                            Id = enrollment.Id,
                            StudentId = enrollment.StudentId,
                            StudentName = enrollment.Student != null ? enrollment.Student.FullName : "Unknown",
                            StudentNumber = enrollment.Student != null ? enrollment.Student.StudentNumber : "Unknown",
                            CourseId = course.Id,
                            CourseTitle = course.Title,
                            CourseCode = course.Code,
                            Grade = enrollment.Grade,
                            LetterGrade = enrollment.LetterGrade,
                        }
                    }
                ).ToListAsync();
            }
            catch (System.Exception)
            {
                logger.LogError("Doctor with id {id} fail to get student grades", doctorId);
                throw;
            }
        }

        public async Task<bool?> FinishEnrollmentsInSemester(FinishSemester dto, int doctorId)
        {
            try
            {
                if (!await context.Doctors.AnyAsync(d => d.Id == doctorId))
                    throw new AuthenticationException("you are not doctor");

                // Bulk update - single database round trip
                var updatedCount = await context.Enrollments
                    .Where(e => e.Semester == dto.Semester &&
                               e.IsActive &&
                               e.CourseId == dto.CourseId)
                    .ExecuteUpdateAsync(setters => setters
                        .SetProperty(e => e.IsActive, false)
                        .SetProperty(e => e.CompletionDate, DateTime.UtcNow)
                        .SetProperty(e => e.Status, "Completed"));

                return updatedCount > 0;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to finish enrollments");
                throw;
            }
        }

    }
}