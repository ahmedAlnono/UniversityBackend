using Microsoft.EntityFrameworkCore;
using University.Data;
using University.DTOs;
using University.Models;
using University.Services.Interfaces;

namespace University.Services
{
    public class EnrollmentService(
        AppDbContext context,
        ILogger<EnrollmentService> logger
    ) : IEnrollmentService
    {
        public async Task<int> CreateEnrollment(CreateEnrollmentDto dto)
        {
            try
            {
                // check if enrollment exist
                if (await context.Enrollments.AnyAsync(e => e.CourseId == dto.CourseId && e.StudentId == dto.StudentId))
                {
                    throw new Exception("enrollment allready exist");
                }
                var course = await context.Courses
                .Include(c => c.DepartmentId)
                .FirstOrDefaultAsync(
                    c => c.Id == dto.CourseId
                );
                var enrollment = new Enrollment
                {
                    StudentId = dto.StudentId,
                    CourseId = dto.CourseId,
                    Status = "Enrolled"
                };
                context.Enrollments.Add(enrollment);
                await context.SaveChangesAsync();
                return enrollment.Id;
            }
            catch (System.Exception)
            {
                logger.LogWarning("fail to create new enrollment");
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
                    var validStatuses = new[] { "Enrolled", "Completed", "Dropped", "Failed" };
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
                    enrollment.Grade = dto.Grade;
                    enrollment.LetterGrade = dto.LetterGrade ?? CalculateLetterGrade(dto.Grade);
                }

                enrollment.Grade = dto.Grade;
                enrollment.LetterGrade = dto.LetterGrade;
                if (dto.CompletionDate is not null)
                {
                    enrollment.CompletionDate = dto.CompletionDate;
                }
                await context.SaveChangesAsync();
                return true;
            }
            catch (System.Exception)
            {
                logger.LogWarning("fail to update enrollment");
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
                        // StudentName = e.Student.FullName,
                        StudentName = e.Student != null ? e.Student.FullName : "no student",
                        CourseId = e.CourseId,
                        // CourseTitle = e.Course.Title,
                        CourseTitle = e.Course != null ? e.Course.Title : "no course",
                        // CourseCode = e.Course.Code,
                        CourseCode = e.Course != null ? e.Course.Code : "no course",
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
                .Include(e => e.Grade)
                .Include(e => e.Course)
                .Where(e => e.StudentId == studentId && e.Course != null)
                .Select(e => new
                {
                    Grade = e.Grade,
                    HoursPerWeek = e.Course!.HoursPerWeek
                }).ToListAsync();

                if (enrollments.Count < 1)
                {
                    throw new Exception("No Enrollments to get gpa");
                }
                int hours = 0;
                double grades = 0;
                for (int i = 0; i < enrollments.Count; i++)
                {
                    hours += enrollments[i].HoursPerWeek;
                    grades += enrollments[i].Grade * enrollments[i].HoursPerWeek;
                }
                double GPA = grades / hours;

                student.CurrentGPA = GPA;

                return GPA;
            }
            catch (System.Exception)
            {

                throw;
            }
        }

        // ==================== NEW SERVICE FUNCTIONS ====================

        // 1. Drop Enrollment with Authorization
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

                // Update status instead of deleting (soft delete)
                enrollment.Status = "Dropped";
                enrollment.CompletionDate = DateTime.UtcNow;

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

        // 2. Bulk Enroll Students
        public async Task<BulkEnrollmentResultDto> BulkEnrollStudentsAsync(int courseId, List<int> studentIds)
        {
            var result = new BulkEnrollmentResultDto
            {
                Total = studentIds.Count,
                Successful = 0,
                Failed = 0,
                Errors = new List<string>()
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

        // 3. Get Course Statistics
        public async Task<CourseStatisticsDto> GetCourseStatisticsAsync(int courseId)
        {
            try
            {
                var enrollments = await context.Enrollments
                    .Where(e => e.CourseId == courseId)
                    .ToListAsync();

                var completedEnrollments = enrollments.Where(e => e.Status == "Completed").ToList();

                var stats = new CourseStatisticsDto
                {
                    TotalEnrolled = enrollments.Count,
                    Completed = enrollments.Count(e => e.Status == "Completed"),
                    Dropped = enrollments.Count(e => e.Status == "Dropped"),
                    AverageGrade = completedEnrollments.Any()
                        ? completedEnrollments.Average(e => e.Grade)
                        : 0,
                    PassRate = completedEnrollments.Any()
                        ? (double)completedEnrollments.Count(e => e.Grade >= 60) / completedEnrollments.Count * 100
                        : 0,
                    GradeDistribution = new Dictionary<string, int>
                    {
                        ["A"] = completedEnrollments.Count(e => e.Grade >= 90),
                        ["B"] = completedEnrollments.Count(e => e.Grade >= 80 && e.Grade < 90),
                        ["C"] = completedEnrollments.Count(e => e.Grade >= 70 && e.Grade < 80),
                        ["D"] = completedEnrollments.Count(e => e.Grade >= 60 && e.Grade < 70),
                        ["F"] = completedEnrollments.Count(e => e.Grade < 60)
                    }
                };

                return stats;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to get course statistics for {CourseId}", courseId);
                throw;
            }
        }

        // 4. Get Single Enrollment Details with Authorization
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

        // 5. Update Grade Only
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

        }
}