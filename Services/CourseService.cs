using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using University.Data;
using University.DTOs;
using University.Models;
using University.Services.Interfaces;

namespace University.Services
{
    public class CourseService(
        AppDbContext context,
        ILogger<CourseService> logger,
        IMemoryCache memoryCache
    ) : ICourseService
    {
        private const string COURSE_CACHE_KEY = "course_";
        private const string DOCTOR_COURSES_CACHE_KEY_PREFIX = "docto_courses_";
        private const string STUDENT_COURSES_CACHE_KEY_PREFIX = "student_courses_";
        private const int CACHE_DURATION_MINUTES = 30;
        public async Task<int?> CreateCourseAsync(CreateCourseDto dto, int headOfDepartmentId)
        {
            try
            {
                if (await context.Courses.AnyAsync(c => c.Code == dto.Code))
                {
                    throw new Exception("Course code allready exist");
                }

                var department = await context.Departments
                .Include("HeadOfDepartmentId")
                .Include("Programs")
                .FirstOrDefaultAsync(d => d.Id == dto.DepartmentId)
                ?? throw new Exception("department not found");

                if (department.HeadOfDepartmentId != headOfDepartmentId)
                {
                    throw new Exception("the doctor cann't create course for athor department");
                }
                var program = (department?.Programs?.FirstOrDefault(p => p.Id == dto.ProgramId))
                ?? throw new Exception("The program not in department");

                var course = new Course
                {
                    Title = dto.Title,
                    Code = dto.Code,
                    Description = dto.Description,
                    Credits = dto.Credits,
                    HoursPerWeek = dto.HoursPerWeek,
                    DepartmentId = dto.DepartmentId,
                    ProgramId = dto.ProgramId,
                    DoctorId = dto.DoctorId,
                    PrerequisiteCourseId = dto.PrerequisiteCourseId,
                    MaxStudents = dto.MaxStudents,
                    Semester = dto.Semester,
                    AcademicYear = dto.AcademicYear,
                };
                context.Courses.Add(course);
                await context.SaveChangesAsync();
                return course.Id;
            }
            catch (Exception)
            {
                logger.LogWarning("Fail to create new course");
                throw;
            }
        }

        public async Task<bool?> UpdateCourseAsync(UpdateCourseDto dto)
        {
            try
            {
                var course = await context
                .Courses
                .FirstOrDefaultAsync(c => c.Id == dto.CourseId)
                ?? throw new Exception("Course not found");

                course.Title = dto.Title;
                course.Description = dto.Description;
                course.Credits = dto.Credits;
                course.HoursPerWeek = dto.HoursPerWeek;
                course.DoctorId = dto.DoctorId;
                course.PrerequisiteCourseId = dto.PrerequisiteCourseId;
                course.MaxStudents = dto.MaxStudents;
                course.IsActive = dto.IsActive;

                await context.SaveChangesAsync();
                return true;
            }
            catch (System.Exception)
            {
                logger.LogWarning("fail to create new course");
                throw;
            }
        }

        public async Task<int?> CreateCourseMaterialAsync(CreateCourseMaterialDto dto, int doctorId)
        {
            try
            {
                if (!await context.Doctors.AnyAsync(d=>d.Id == doctorId))
                {
                    throw new Exception("you are not doctor");
                }
                if (!await context.Courses.AnyAsync(
                    c => c.Id == dto.CourseId &&
                    c.DoctorId == doctorId
                ))
                {
                    throw new Exception("Course not found or doctor not allowed to create material");
                }
                var material = new CourseMaterial
                {
                    Title = dto.Title,
                    Description = dto.Description,
                    CourseId = dto.CourseId,
                    MaterialType = dto.MaterialType,
                    FileUrl = dto.FileUrl,
                    DoctorId = doctorId,
                    StartDate =dto.StartDate
                };

                context.CourseMaterials.Add(material);
                await context.SaveChangesAsync();
                return material.Id;
            }
            catch (System.Exception ex)
            {
                logger.LogWarning(ex , "fail to create course material with doctorId {id}", doctorId);
                throw;
            }
        }

        public async Task<IEnumerable<CourseDto>?> SearchAvilableCoursesAsync(int StudentId)
        {
            try
            {
                var student = await context
                .Students
                .Include(s => s.ProgramId)
                .FirstOrDefaultAsync(s => s.Id == StudentId)
                ?? throw new Exception("student not found");

                var courses = await context
                .Courses
                .Include(c => c.Department)
                .Include(c => c.Program)
                .Include(c => c.Doctor)
                .Where(c => c.ProgramId == student.ProgramId
                && c.Department != null && c.Program != null && c.Doctor != null)
                .Select(c => new CourseDto
                {
                    Id = c.Id,
                    Title = c.Title,
                    Code = c.Code,
                    Description = c.Description,
                    Credits = c.Credits,
                    HoursPerWeek = c.HoursPerWeek,
                    DepartmentId = c.DepartmentId,
                    DepartmentName = c.Department!.Name,
                    ProgramId = c.ProgramId,
                    ProgramName = c.Program!.Name,
                    DoctorId = c.DoctorId,
                    DoctorName = c.Doctor!.FullName,
                    PrerequisiteCourseName = c.PrerequisiteCourse!.Title,
                    MaxStudents = c.MaxStudents,
                    EnrolledStudents = c.EnrolledStudents,
                    Semester = c.Semester,
                    AcademicYear = c.AcademicYear,
                    IsActive = c.IsActive
                }).ToListAsync();

                return courses;
            }
            catch (System.Exception)
            {
                logger.LogWarning("fail to get studnet courses");
                throw;
            }
        }

        public async Task<bool?> AdminStartNewSeason(int DepartmentId, int adminId)
        {
            try
            {
                if (!await context.Admins.AnyAsync(a => a.Id == adminId))
                {
                    throw new Exception("you are not admin");
                }
                var courses = await context.Courses
                .AsNoTracking()
                .Where(c => c.DepartmentId == DepartmentId)
                .Select(c => new CourseEndDate
                {
                    LastEnrollmentDate = c.LastEnrollmentDate
                }).ToArrayAsync();
                for (int i = 0; i < courses.Length; i++)
                {
                    courses[i].LastEnrollmentDate = DateTime.UtcNow.AddMonths(6);
                }
                await context.SaveChangesAsync();
                return true;
            }
            catch (System.Exception ex)
            {
                logger.LogWarning(ex, "fail to start new year");
                throw;
            }
        }
        public async Task<IEnumerable<Course>?> GetAllCoursesAsync(int adminId)
        {
            try
            {
                if(!await context.Admins.AnyAsync(a=>a.Id == adminId))
                {
                    throw new Exception("you are not admin");
                }
                return await context.Courses.ToListAsync();
            }
            catch (System.Exception)
            {
                
                throw;
            }
        }
    
        public async Task<IEnumerable<Course>?> GetDoctorCoursesAsync(int doctorId)
        {
            try
            {
                if(!await context.Doctors.AnyAsync(d=>d.Id == doctorId))
                {
                    throw new Exception("you are not doctor");
                }
                var courses = await context.Courses.Where(c=>c.DoctorId == doctorId).ToListAsync();
                memoryCache.Set(DOCTOR_COURSES_CACHE_KEY_PREFIX, courses);
                return courses;
            }
            catch (System.Exception)
            {
                
                throw;
            }
        }
    }
}