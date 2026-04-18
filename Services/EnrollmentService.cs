using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using University.Data;
using University.DTOs;
using University.Models;
using University.Interfaces;

namespace University.Services
{
    public class EnrollmentService(
        AppDbContext context,
        ILogger<EnrollmentService> logger,
        IMemoryCache memoryCache
    ) : IEnrollmentService
    {
        private const int CACHE_DURATION_MINUTES = 30;
        private const string ENROLLMENT_CACHE_KEY_PREFIX = "enrollment_";
        private const string STUDENT_ENROLLMENTS_CACHE_KEY = "student_enrollments_";

        public async Task<int> CreateEnrollment(CreateEnrollmentDto dto)
        {
            try
            {
                var prevEnrollment = await context.Enrollments
                .FirstOrDefaultAsync(e => e.CourseId == dto.CourseId
                && e.StudentId == dto.StudentId);

                var course = await context.Courses
                .FirstOrDefaultAsync(
                    c => c.Id == dto.CourseId
                ) ?? throw new Exception("Course not found");
                var student = await context.Students
                .FirstOrDefaultAsync(s => s.Id == dto.StudentId && s.IsActive)
                ?? throw new Exception("student not found");

                if (course.PrerequisiteCourseId != 0 && course.PrerequisiteCourse is not null)
                {
                    if (!await context.Enrollments.AnyAsync(e => e.CourseId == course.PrerequisiteCourseId))
                        throw new Exception("couse has prerequired course");
                }
                if (student.ProgramId != course.ProgramId)
                {
                    throw new Exception("this course is not in student program");
                }

                if (course.LastEnrollmentDate < DateTime.Now)
                {
                    throw new Exception("too late to enroll the course");
                }
                if (prevEnrollment is not null)
                {
                    if (prevEnrollment.Status == "Enrolled")
                    {
                        throw new Exception("Student allready enrolled");
                    }
                    if (prevEnrollment.Status == "Dropped" || prevEnrollment.Status == "Faild")
                    {
                        prevEnrollment.Status = "Enrolled";
                        prevEnrollment.EnrollmentDate = DateTime.UtcNow;
                        prevEnrollment.CompletionDate = course.CompletationDate;
                        prevEnrollment.Grade = 0;
                        await context.SaveChangesAsync();
                        return prevEnrollment.Id;
                    }
                }
                if (course.MaxStudents <= course.EnrolledStudents)
                {
                    throw new Exception("course is full with students");
                }
                var isActive = true;
                if (student.CreditRequired > 10)
                {
                    isActive = false;
                }
                var enrollment = new Enrollment
                {
                    StudentId = dto.StudentId,
                    CourseId = dto.CourseId,
                    Status = "Enrolled",
                    Semester = course.Semester,
                    IsActive = isActive
                };
                context.Enrollments.Add(enrollment);
                course.EnrolledStudents += 1;
                await context.SaveChangesAsync();
                return enrollment.Id;
            }
            catch (System.Exception ex)
            {
                logger.LogWarning(ex, "fail to create new enrollment for student {studentId} and course {courseId}", dto.StudentId, dto.CourseId);
                throw;
            }
        }

        public async Task<bool> UpdateEnrollment(UpdateEnrollmentDto dto)
        {
            try
            {
                var enrollment = await context
                .Enrollments
                .FirstOrDefaultAsync(e => e.Id == dto.EnrollmentId)
                ?? throw new Exception("enrollment not found");

                if (!string.IsNullOrWhiteSpace(dto.Status))
                {
                    var validStatuses = new HashSet<string> { "Enrolled", "Completed", "Dropped", "Failed" };
                    if (!validStatuses.Contains(dto.Status))
                    {
                        throw new Exception("Invalid status value");
                    }
                    enrollment.Status = dto.Status;
                    if (dto.Status == "Completed" && !enrollment.CompletionDate.HasValue)
                    {
                        enrollment.CompletionDate = DateTime.UtcNow;
                    }
                }

                if (dto.Grade != 0)
                {
                    if (dto.Grade < 0 || dto.Grade > 100)
                    {
                        throw new ArgumentException("Grade must be between 0 and 100");
                    }
                    enrollment.Grade = dto.Grade;
                    enrollment.LetterGrade = dto.LetterGrade ?? CalculateLetterGrade(dto.Grade);
                }

                enrollment.Grade = dto.Grade;
                enrollment.LetterGrade = dto.LetterGrade;
                if (dto.CompletionDate is not null)
                {
                    enrollment.CompletionDate = dto.CompletionDate;
                }
                InvalidateStudentEnrollmentsCache(enrollment.StudentId);
                await context.SaveChangesAsync();
                return true;
            }
            catch (System.Exception ex)
            {
                logger.LogWarning(ex, "fail to update enrollment {id}", dto.EnrollmentId);
                throw;
            }
        }
        private static string CalculateLetterGrade(double grade)
        {
            return grade switch
            {
                >= 90 => "A",
                >= 80 => "B",
                >= 70 => "C",
                >= 60 => "D",
                _ => "F"
            };
        }
        public async Task<IEnumerable<EnrollmentDto>> GetEnrollmentsByStudentIdAsync(int studentId)
        {
            try
            {
                var enrollments = await context.Enrollments
                    .Include(e => e.Course)
                    .Include(e => e.Student)
                    .Where(e => e.StudentId == studentId)
                    .OrderByDescending(e => e.EnrollmentDate)
                    .Select(e => new EnrollmentDto
                    {
                        Id = e.Id,
                        StudentId = e.StudentId,
                        StudentName = e.Student != null ? e.Student.FullName : "no student",
                        CourseId = e.CourseId,
                        CourseTitle = e.Course != null ? e.Course.Title : "no course",
                        CourseCode = e.Course != null ? e.Course.Code : "no course",
                        Status = e.Status,
                        Grade = e.Grade != null ? e.Grade : 0,
                        LetterGrade = e.LetterGrade,
                        EnrollmentDate = e.EnrollmentDate,
                        CompletionDate = e.CompletionDate
                    })
                    .ToListAsync();
                memoryCache.Set(STUDENT_ENROLLMENTS_CACHE_KEY + studentId, enrollments, TimeSpan.FromMinutes(CACHE_DURATION_MINUTES));
                return enrollments;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to get enrollments for student {StudentId}", studentId);
                throw;
            }
        }

        public async Task<IEnumerable<EnrollmentDto>> GetEnrollmentsByCourseIdAsync(int courseId)
        {
            try
            {
                var enrollments = await context.Enrollments
                    .Include(e => e.Course)
                    .Include(e => e.Student)
                    .Where(e => e.CourseId == courseId && e.Student != null && e.Course != null)
                    .OrderBy(e => e.Student!.FullName)
                    .Select(e => new EnrollmentDto
                    {
                        Id = e.Id,
                        StudentId = e.StudentId,
                        StudentName = e.Student!.FullName,
                        StudentNumber = e.Student.StudentNumber,
                        CourseId = e.CourseId,
                        CourseTitle = e.Course!.Title,
                        CourseCode = e.Course.Code,
                        Status = e.Status,
                        Grade = e.Grade,
                        LetterGrade = e.LetterGrade,
                        EnrollmentDate = e.EnrollmentDate,
                        CompletionDate = e.CompletionDate
                    })
                    .ToListAsync();

                return enrollments;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to get enrollments for course {CourseId}", courseId);
                throw;
            }
        }
        public async Task<bool> IsStudentEnrolledInCourseAsync(int studentId, int courseId)
        {
            try
            {
                return await context.Enrollments
                    .AnyAsync(e => e.StudentId == studentId &&
                                  e.CourseId == courseId &&
                                  e.Status == "Enrolled");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to check enrollment for student {StudentId} in course {CourseId}",
                    studentId, courseId);
                throw;
            }
        }

        public async Task<int> GetEnrollmentCountByCourseIdAsync(int courseId)
        {
            try
            {
                return await context.Enrollments
                    .CountAsync(e => e.CourseId == courseId && e.Status == "Enrolled");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to get enrollment count for course {CourseId}", courseId);
                throw;
            }
        }

        public async Task<double> GetStudentGPA(int studentId)
        {
            try
            {
                var student = await context.Students
                .Include(s => s.CurrentGPA)
                .FirstOrDefaultAsync(s => s.Id == studentId)
                ?? throw new Exception("student not fount");


                var enrollments = await context.Enrollments
                .AsNoTracking()
                .Where(e => e.StudentId == studentId
                && e.Course != null
                && e.Status == "Completed")
                .Select(e => new
                {
                    Grade = e.Grade,
                    HoursPerWeek = e.Course!.HoursPerWeek
                }).ToListAsync();

                if (enrollments.Count == 0)
                {
                    throw new Exception("No Enrollments to get gpa");
                }
                double TotalGrades = enrollments.Sum(r => r.Grade ?? 0 * r.HoursPerWeek);
                int TotalHours = enrollments.Sum(r => r.HoursPerWeek);
                if (TotalHours == 0)
                {
                    throw new Exception();
                }
                double GPA = TotalGrades / TotalHours;
                student.CurrentGPA = GPA;
                await context.SaveChangesAsync();
                return GPA;
                // int hours = 0;
                // double grades = 0;
                // for (int i = 0; i < enrollments.Count; i++)
                // {
                //     hours += enrollments[i].HoursPerWeek;
                //     grades += enrollments[i].Grade * enrollments[i].HoursPerWeek;
                // }
                // double GPA = grades / hours;

                // student.CurrentGPA = GPA;

                // return GPA;
            }
            catch (System.Exception ex)
            {
                logger.LogError(ex, "Failed to calculate GPA for student {StudentId}", studentId);
                throw;
            }
        }

        public async Task<bool> DropEnrollment(int enrollmentId, int userId, string userRole)
        {
            try
            {
                var enrollment = await context.Enrollments
                    .Include(e => e.Course)
                    .FirstOrDefaultAsync(e => e.Id == enrollmentId)
                    ?? throw new KeyNotFoundException("Enrollment not found");

                // Check authorization
                if (userRole == "Student" && enrollment.StudentId != userId)
                {
                    throw new UnauthorizedAccessException("You can only drop your own enrollments");
                }
                if (enrollment.Status == "Dropped")
                {
                    logger.LogWarning("try to drop dropped enrollment");
                    return false;
                }
                // Update status instead of deleting (soft delete)
                enrollment.Status = "Dropped";
                enrollment.CompletionDate = DateTime.UtcNow;
                enrollment.Course?.EnrolledStudents -= 1;

                await context.SaveChangesAsync();
                logger.LogInformation("Enrollment {EnrollmentId} dropped by user {UserId}", enrollmentId, userId);

                return true;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to drop enrollment {EnrollmentId}", enrollmentId);
                throw;
            }
        }

        public async Task<BulkEnrollmentResultDto> BulkEnrollStudentsAsync(int courseId, List<int> studentIds)
        {
            var result = new BulkEnrollmentResultDto
            {
                Total = studentIds.Count,
                Successful = 0,
                Failed = 0,
                Errors = []
            };

            try
            {
                var course = await context.Courses.FindAsync(courseId)
                    ?? throw new KeyNotFoundException("Course not found");

                foreach (var studentId in studentIds)
                {
                    try
                    {
                        // Check if already enrolled
                        var exists = await context.Enrollments
                            .AnyAsync(e => e.CourseId == courseId && e.StudentId == studentId);

                        if (exists)
                        {
                            result.Failed++;
                            result.Errors.Add($"Student {studentId} already enrolled");
                            continue;
                        }

                        var enrollment = new Enrollment
                        {
                            StudentId = studentId,
                            CourseId = courseId,
                            Status = "Enrolled",
                            EnrollmentDate = DateTime.UtcNow
                        };

                        context.Enrollments.Add(enrollment);
                        result.Successful++;
                    }
                    catch (Exception ex)
                    {
                        result.Failed++;
                        result.Errors.Add($"Student {studentId}: {ex.Message}");
                    }
                }

                await context.SaveChangesAsync();
                logger.LogInformation("Bulk enrollment completed: {Successful}/{Total} successful",
                    result.Successful, result.Total);

                return result;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Bulk enrollment failed for course {CourseId}", courseId);
                throw;
            }
        }

        public async Task<CourseStatisticsDto> GetCourseStatisticsAsync(int courseId)
        {
            try
            {
                var stats = await context.Enrollments
                               .AsNoTracking()
                               .Where(e => e.CourseId == courseId)
                               .GroupBy(e => 1) // group all into one
                               .Select(g => new CourseStatisticsDto
                               {
                                   TotalEnrolled = g.Count(),
                                   Completed = g.Count(e => e.Status == "Completed"),
                                   Dropped = g.Count(e => e.Status == "Dropped"),
                                   AverageGrade = g.Where(e => e.Status == "Completed").Any()
                                       ? g.Where(e => e.Status == "Completed").Average(e => e.Grade ?? 0)
                                       : 0,
                                   PassRate = g.Where(e => e.Status == "Completed").Any()
                                       ? (double)g.Count(e => e.Status == "Completed" && (e.Grade ?? 0) >= 60)
                                         / g.Count(e => e.Status == "Completed") * 100
                                       : 0
                               })
                               .FirstOrDefaultAsync();

                if (stats == null)
                {
                    return new CourseStatisticsDto();
                }

                // Grade distribution (separate lightweight query)
                stats.GradeDistribution = await context.Enrollments
                    .AsNoTracking()
                    .Where(e => e.CourseId == courseId && e.Status == "Completed")
                    .GroupBy(e =>
                        e.Grade >= 90 ? "A" :
                        e.Grade >= 80 ? "B" :
                        e.Grade >= 70 ? "C" :
                        e.Grade >= 60 ? "D" : "F")
                    .ToDictionaryAsync(g => g.Key, g => g.Count());

                return stats;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to get course statistics for {CourseId}", courseId);
                throw;
            }
        }

        public async Task<EnrollmentDto> GetEnrollmentDetailsAsync(int enrollmentId, int userId, string userRole)
        {
            try
            {
                var enrollment = await context.Enrollments
                    .Include(e => e.Student)
                    .Include(e => e.Course)
                    .FirstOrDefaultAsync(e => e.Id == enrollmentId)
                    ?? throw new KeyNotFoundException("Enrollment not found");

                // Authorization check
                if (userRole == "Student" && enrollment.StudentId != userId)
                {
                    throw new UnauthorizedAccessException("You can only view your own enrollments");
                }

                return new EnrollmentDto
                {
                    Id = enrollment.Id,
                    StudentId = enrollment.StudentId,
                    StudentName = enrollment.Student?.FullName ?? "Unknown",
                    StudentNumber = enrollment.Student?.StudentNumber ?? "N/A",
                    CourseId = enrollment.CourseId,
                    CourseTitle = enrollment.Course?.Title ?? "Unknown",
                    CourseCode = enrollment.Course?.Code ?? "N/A",
                    Status = enrollment.Status,
                    Grade = enrollment.Grade,
                    LetterGrade = enrollment.LetterGrade,
                    EnrollmentDate = enrollment.EnrollmentDate,
                    CompletionDate = enrollment.CompletionDate
                };
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to get enrollment details for {EnrollmentId}", enrollmentId);
                throw;
            }
        }
        public async Task<bool> UpdateGradeAsync(int enrollmentId, double grade, string? feedback)
        {
            try
            {
                var enrollment = await context.Enrollments
                    .FirstOrDefaultAsync(e => e.Id == enrollmentId)
                    ?? throw new KeyNotFoundException("Enrollment not found");

                // Validate grade range
                if (grade < 0 || grade > 100)
                {
                    throw new ArgumentException("Grade must be between 0 and 100");
                }

                enrollment.Grade = grade;
                enrollment.LetterGrade = CalculateLetterGrade(grade);

                if (grade >= 60 && enrollment.Status != "Completed")
                {
                    enrollment.Status = "Completed";
                    enrollment.CompletionDate = DateTime.UtcNow;
                }

                await context.SaveChangesAsync();
                logger.LogInformation("Grade updated for enrollment {EnrollmentId}: {Grade}", enrollmentId, grade);

                return true;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to update grade for enrollment {EnrollmentId}", enrollmentId);
                throw;
            }
        }
        private void InvalidateStudentEnrollmentsCache(int studentId)
        {
            string cacheKey = $"{ENROLLMENT_CACHE_KEY_PREFIX}{studentId}";
            memoryCache.Remove(cacheKey);
        }
    }
}