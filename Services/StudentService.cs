using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using University.Data;
using University.DTOs;
using University.Helpers;
using University.Models;
using University.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace University.Services
{
    public class StudentService(
        AppDbContext context,
        IPasswordService passwordService,
        ILogger<StudentService> logger) : IStudentService
    {
        // ==================== CREATE STUDENT ====================

        public async Task<StudentDto> CreateStudentAsync(CreateStudentDto dto, int doctorId)
        {
            try
            {
                if (!await context.Doctors.AnyAsync(d => d.Id == doctorId))
                {
                    throw new Exception("you are not doctor");
                }
                // Check if email already exists
                var existingEmail = await context.Students
                    .AnyAsync(s => s.Email == dto.Email);

                if (existingEmail)
                    throw new InvalidOperationException("Email already exists");

                // Check if student number already exists
                var existingStudentNumber = await context.Students
                    .AnyAsync(s => s.StudentNumber == dto.StudentNumber);

                if (existingStudentNumber)
                    throw new InvalidOperationException("Student number already exists");

                // Validate department if provided
                if (dto.DepartmentId.HasValue)
                {
                    var departmentExists = await context.Departments
                        .AnyAsync(d => d.Id == dto.DepartmentId);

                    if (!departmentExists)
                        throw new KeyNotFoundException("Department not found");
                }

                // Validate program if provided
                if (dto.ProgramId > 0)
                {
                    var programExists = await context.Programms
                        .AnyAsync(p => p.Id == dto.ProgramId);

                    if (!programExists)
                        throw new KeyNotFoundException("Program not found");
                }

                // Generate password hash and salt
                passwordService.CreatePasswordHash(dto.Password,
                    out byte[] passwordHash, out byte[] passwordSalt);

                var student = new Student
                {
                    FirstName = dto.FirstName,
                    LastName = dto.LastName,
                    Email = dto.Email,
                    PasswordHash = passwordHash,
                    PasswordSalt = passwordSalt,
                    PhoneNumber = dto.PhoneNumber,
                    StudentNumber = dto.StudentNumber,
                    DepartmentId = dto.DepartmentId,
                    ProgramId = dto.ProgramId,
                    CurrentSemester = dto.CurrentSemester ?? 1,
                    EnrollmentDate = DateTime.UtcNow,
                    IsActive = true,
                    CurrentGPA = 0,
                    TotalCredits = 0,
                    CreatedAt = DateTime.UtcNow
                };

                context.Students.Add(student);
                await context.SaveChangesAsync();

                logger.LogInformation("Student created successfully: {StudentNumber}", student.StudentNumber);

                return MapToStudentDto(student);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to create student");
                throw;
            }
        }

        // ==================== Activate Student =====================
        public async Task<bool?> AdminActivateStudentAsync(int adminId, int studentId)
        {
            try
            {
                if (!await context.Admins.AnyAsync(a => a.Id == adminId))
                {
                    throw new Exception("you are not admin");
                }
                var student = await context.Students
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == studentId)
                ?? throw new Exception("student not found");
                if (student.IsActive)
                {
                    return true;
                }
                student.IsActive = true;
                await context.SaveChangesAsync();
                return true;
            }
            catch (System.Exception)
            {
                logger.LogWarning("admin fail to activate student with id {studentId}", studentId);
                throw;
            }
        }

        public async Task<bool?> DoctorActivateStudentAsync(int doctorId, int studentId)
        {
            try
            {
                if (!await context.Doctors.AnyAsync(d => d.Id == doctorId))
                {
                    throw new Exception("you are not doctor");
                }
                var student = await context.Students
                .FirstOrDefaultAsync(s => s.Id == studentId)
                ?? throw new Exception("student not found");
                if (student.IsActive)
                {
                    return true;
                }
                student.IsActive = true;
                await context.SaveChangesAsync();
                return true;
            }
            catch (System.Exception)
            {

                throw;
            }
        }

        // ==================== GET STUDENT BY ID ====================

        public async Task<StudentDto> GetStudentByIdAsync(int id)
        {
            try
            {
                var student = await context.Students
                    .Include(s => s.Department)
                    .Include(s => s.Program)
                    .Include(s => s.Enrollments)
                    !.ThenInclude(e => e.Course)
                    .FirstOrDefaultAsync(s => s.Id == id) ?? throw new KeyNotFoundException($"Student with ID {id} not found");
                return MapToStudentDto(student);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to get student by ID {StudentId}", id);
                throw;
            }
        }

        // ==================== GET STUDENT DETAILS (with all related data) ====================

        public async Task<StudentDetailDto> GetStudentDetailsAsync(int id)
        {
            try
            {
                var student = await context.Students
                    .Include(s => s.Department)
                    .Include(s => s.Program)
                    .Include(s => s.Enrollments)
                    !.ThenInclude(e => e.Course)
                    .ThenInclude(c => c!.Doctor)
                    .Include(s => s.AssignmentSubmissions)
                    !.ThenInclude(a => a.Assignment)
                    .Include(s => s.ExamResults)
                    !.ThenInclude(e => e.Exam)
                    .Include(s => s.Attendances)
                    .FirstOrDefaultAsync(s => s.Id == id) ?? throw new KeyNotFoundException($"Student with ID {id} not found");
                return new StudentDetailDto
                {
                    Id = student.Id,
                    FullName = student.FullName,
                    Email = student.Email,
                    PhoneNumber = student.PhoneNumber,
                    StudentNumber = student.StudentNumber ?? "NoNumber",
                    DepartmentName = student.Department?.Name ?? "NoDepartment",
                    ProgramName = student.Program?.Name ?? "NoProgram",
                    CurrentSemester = student.CurrentSemester,
                    CurrentGPA = student.CurrentGPA,
                    TotalCredits = student.TotalCredits,
                    CreditsRequired = student.CreditRequired,
                    IsActive = student.IsActive,
                    EnrollmentDate = student.EnrollmentDate,
                    CreatedAt = student.CreatedAt,

                    // Current Enrollments
                    CurrentCourses = student.Enrollments?
                        .Where(e => e.Status == "Enrolled")
                        .Select(e => new CourseSummaryDto
                        {
                            CourseId = e.CourseId,
                            CourseCode = e.Course!.Code,
                            CourseTitle = e.Course.Title,
                            Credits = e.Course.Credits,
                            DoctorName = e.Course.Doctor?.FullName!,
                            Status = e.Status,
                            Grade = e.Grade,
                            LetterGrade = e.LetterGrade!
                        }).ToList() ?? [],

                    // Completed Courses
                    CompletedCourses = student.Enrollments?
                        .Where(e => e.Status == "Completed")
                        .Select(e => new CourseSummaryDto
                        {
                            CourseId = e.CourseId,
                            CourseCode = e.Course!.Code,
                            CourseTitle = e.Course.Title,
                            Credits = e.Course.Credits,
                            DoctorName = e.Course.Doctor?.FullName!,
                            Status = e.Status,
                            Grade = e.Grade,
                            LetterGrade = e.LetterGrade!,
                            CompletionDate = e.CompletionDate
                        }).ToList() ?? [],

                    // Attendance Summary
                    AttendanceRate = student.Attendances != null && student.Attendances.Any()
                        ? student.Attendances.Average(a => a.Status == "Present" ? 100 : 0)
                        : 0,

                    // Academic Standing
                    AcademicStanding = CalculateAcademicStanding(student.CurrentGPA),

                    // Progress
                    ProgressPercentage = student.CreditRequired > 0
                        ? (student.TotalCredits / student.CreditRequired) * 100
                        : 0
                };
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to get student details for ID {StudentId}", id);
                throw;
            }
        }

        // ==================== UPDATE STUDENT ====================

        public async Task<StudentDto> UpdateStudentAsync(int studentId, UpdateStudentDto dto, int? requestingUserId = null, string? requestingRole = null)
        {
            try
            {
                var student = await context.Students
                    .Include(s => s.Department)
                    .FirstOrDefaultAsync(s => s.Id == studentId)
                    ?? throw new KeyNotFoundException($"Student with ID {studentId} not found");

                // Check if student is updating their own profile or if requester is admin/doctor
                if (requestingUserId.HasValue && requestingRole != null)
                {
                    if (requestingRole == "Student" && requestingUserId != studentId)
                    {
                        throw new UnauthorizedAccessException("You can only update your own profile");
                    }

                    if (requestingRole == "Doctor" && student.DepartmentId != dto.DepartmentId)
                    {
                        var doctor = await context.Doctors.FindAsync(requestingUserId);
                        if (doctor?.DepartmentId != student.DepartmentId)
                        {
                            throw new UnauthorizedAccessException("You can only update students in your department");
                        }
                    }
                }

                // Update basic information
                if (!string.IsNullOrWhiteSpace(dto.FirstName))
                    student.FirstName = dto.FirstName;

                if (!string.IsNullOrWhiteSpace(dto.LastName))
                    student.LastName = dto.LastName;

                if (!string.IsNullOrWhiteSpace(dto.PhoneNumber))
                    student.PhoneNumber = dto.PhoneNumber;

                if (dto.DepartmentId.HasValue && dto.DepartmentId != student.DepartmentId)
                {
                    var departmentExists = await context.Departments.AnyAsync(d => d.Id == dto.DepartmentId);
                    if (!departmentExists)
                        throw new KeyNotFoundException("Department not found");

                    student.DepartmentId = dto.DepartmentId;
                }
                student.CurrentSemester = dto.CurrentSemester ?? 1;

                if (dto.IsActive.HasValue)
                    student.IsActive = dto.IsActive.Value;

                student.UpdatedAt = DateTime.UtcNow;

                await context.SaveChangesAsync();
                logger.LogInformation("Student {StudentId} updated successfully", studentId);

                return await GetStudentByIdAsync(studentId);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to update student {StudentId}", studentId);
                throw;
            }
        }

        // ==================== UPDATE STUDENT GPA (Internal) ====================

        public async Task<bool> UpdateStudentGPAAsync(int studentId)
        {
            try
            {
                var completedEnrollments = await context.Enrollments
                    .Where(e => e.StudentId == studentId && e.Status == "Completed")
                    .Include(e => e.Course)
                    .ToListAsync();

                if (!completedEnrollments.Any())
                {
                    logger.LogInformation("No completed enrollments for student {StudentId}", studentId);
                    return false;
                }

                double totalPoints = 0;
                int totalCredits = 0;

                foreach (var enrollment in completedEnrollments)
                {
                    if (enrollment.Course != null && enrollment.Grade > 0)
                    {
                        var gradePoints = GradeToGradePoints(enrollment.LetterGrade);
                        totalPoints += gradePoints * enrollment.Course.Credits;
                        totalCredits += enrollment.Course.Credits;
                    }
                }

                var gpa = totalCredits > 0 ? totalPoints / totalCredits : 0;

                var student = await context.Students.FindAsync(studentId);
                if (student != null)
                {
                    student.CurrentGPA = Math.Round(gpa, 2);
                    student.TotalCredits = totalCredits;
                    await context.SaveChangesAsync();
                }

                return true;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to update GPA for student {StudentId}", studentId);
                throw;
            }
        }

        // ==================== GET ALL STUDENTS (with filtering and pagination) ====================

        public async Task<(IEnumerable<StudentDto> Items, int TotalCount, int TotalPages)>
            GetAllStudentsAsync(StudentQueryParameters parameters)
        {
            try
            {
                var query = context.Students
                    .Include(s => s.Department)
                    .Include(s => s.Program)
                    .AsNoTracking();

                // Apply filters
                if (!string.IsNullOrWhiteSpace(parameters.SearchTerm))
                {
                    query = query.Where(s =>
                        s.FirstName.Contains(parameters.SearchTerm) ||
                        s.LastName.Contains(parameters.SearchTerm) ||
                        s.Email.Contains(parameters.SearchTerm) ||
                        (s.StudentNumber != null && s.StudentNumber.Contains(parameters.SearchTerm)));
                }

                if (parameters.DepartmentId.HasValue)
                {
                    query = query.Where(s => s.DepartmentId == parameters.DepartmentId);
                }

                if (parameters.ProgramId.HasValue)
                {
                    query = query.Where(s => s.ProgramId == parameters.ProgramId);
                }

                if (parameters.MinGPA.HasValue)
                {
                    query = query.Where(s => s.CurrentGPA >= parameters.MinGPA);
                }

                if (parameters.IsActive.HasValue)
                {
                    query = query.Where(s => s.IsActive == parameters.IsActive);
                }

                var totalCount = await query.CountAsync();
                var totalPages = (int)Math.Ceiling(totalCount / (double)parameters.PageSize);

                // Apply sorting
                query = parameters.SortBy?.ToLower() switch
                {
                    "name" => parameters.SortDescending
                        ? query.OrderByDescending(s => s.LastName).ThenBy(s => s.FirstName)
                        : query.OrderBy(s => s.LastName).ThenBy(s => s.FirstName),
                    "gpa" => parameters.SortDescending
                        ? query.OrderByDescending(s => s.CurrentGPA)
                        : query.OrderBy(s => s.CurrentGPA),
                    _ => query.OrderBy(s => s.Id)
                };

                var students = await query
                    .Skip((parameters.PageNumber - 1) * parameters.PageSize)
                    .Take(parameters.PageSize)
                    .Select(s => new StudentDto
                    {
                        Id = s.Id,
                        FullName = s.FullName,
                        Email = s.Email,
                        PhoneNumber = s.PhoneNumber,
                        StudentNumber = s.StudentNumber ?? "NoNumber",
                        DepartmentName = s.Department != null ? s.Department.Name : "NoDepartment",
                        ProgramName = s.Program != null ? s.Program.Name : "NoProgram",
                        CurrentSemester = s.CurrentSemester,
                        CurrentGPA = s.CurrentGPA,
                        TotalCredits = s.TotalCredits,
                        IsActive = s.IsActive,
                        EnrollmentDate = s.EnrollmentDate
                    })
                    .ToListAsync();

                return (students, totalCount, totalPages);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to get all students");
                throw;
            }
        }
        // ==================== GET STUDENTS BY DEPARTMENT ====================

        public async Task<IEnumerable<StudentDto>> GetStudentsByDepartmentAsync(int departmentId)
        {
            try
            {
                var department = await context.Departments.FindAsync(departmentId) ?? throw new KeyNotFoundException("Department not found");
                var students = await context.Students
                    .Include(s => s.Department)
                    .Include(s => s.Program)
                    .Where(s => s.DepartmentId == departmentId && s.IsActive)
                    .OrderBy(s => s.LastName)
                    .ThenBy(s => s.FirstName)
                    .Select(s => MapToStudentDto(s))
                    .ToListAsync();

                return students;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to get students for department {DepartmentId}", departmentId);
                throw;
            }
        }

        // ==================== GET STUDENTS BY PROGRAM ====================

        public async Task<IEnumerable<StudentDto>> GetStudentsByProgramAsync(int programId)
        {
            try
            {
                var program = await context.Programms.FindAsync(programId) ?? throw new KeyNotFoundException("Program not found");
                var students = await context.Students
                    .Include(s => s.Department)
                    .Include(s => s.Program)
                    .Where(s => s.ProgramId == programId && s.IsActive)
                    .OrderBy(s => s.LastName)
                    .ThenBy(s => s.FirstName)
                    .Select(s => MapToStudentDto(s))
                    .ToListAsync();

                return students;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to get students for program {ProgramId}", programId);
                throw;
            }
        }

        // ==================== DELETE STUDENT (Soft Delete) ====================

        public async Task<bool> DeleteStudentAsync(int studentId, int adminId)
        {
            try
            {
                // Verify admin
                var admin = await context.Admins.FindAsync(adminId) ?? throw new UnauthorizedAccessException("Admin not found");
                var student = await context.Students.FindAsync(studentId) ?? throw new KeyNotFoundException($"Student with ID {studentId} not found");

                // Soft delete
                student.IsActive = false;
                student.UpdatedAt = DateTime.UtcNow;

                await context.SaveChangesAsync();
                logger.LogInformation("Student {StudentId} deactivated by admin {AdminId}", studentId, adminId);

                return true;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to delete student {StudentId}", studentId);
                throw;
            }
        }

        // ==================== HARD DELETE STUDENT (Admin only) ====================

        public async Task<bool> HardDeleteStudentAsync(int studentId, int adminId)
        {
            using var transaction = await context.Database.BeginTransactionAsync();

            try
            {
                // Verify admin
                var admin = await context.Admins.FindAsync(adminId) ?? throw new UnauthorizedAccessException("Admin not found");
                var student = await context.Students
                    .Include(s => s.Enrollments)
                    .Include(s => s.AssignmentSubmissions)
                    .Include(s => s.ExamResults)
                    .Include(s => s.Attendances)
                    .FirstOrDefaultAsync(s => s.Id == studentId) ?? throw new KeyNotFoundException($"Student with ID {studentId} not found");

                // Remove all related data
                if (student.Enrollments != null)
                    context.Enrollments.RemoveRange(student.Enrollments);

                if (student.AssignmentSubmissions != null)
                    context.AssignmentSubmissions.RemoveRange(student.AssignmentSubmissions);

                if (student.ExamResults != null)
                    context.ExamResults.RemoveRange(student.ExamResults);

                if (student.Attendances != null)
                    context.Attendances.RemoveRange(student.Attendances);

                // Remove student
                context.Students.Remove(student);

                await context.SaveChangesAsync();
                await transaction.CommitAsync();

                logger.LogWarning("Student {StudentId} permanently deleted by admin {AdminId}", studentId, adminId);

                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                logger.LogError(ex, "Failed to hard delete student {StudentId}", studentId);
                throw;
            }
        }

        // ==================== CHANGE STUDENT PASSWORD ====================

        public async Task<bool> ChangePasswordAsync(int studentId, string currentPassword, string newPassword)
        {
            try
            {
                var student = await context.Students.FindAsync(studentId) ?? throw new KeyNotFoundException("Student not found");

                // Verify current password
                if (!passwordService.VerifyPasswordHash(currentPassword, student.PasswordHash, student.PasswordSalt))
                    throw new UnauthorizedAccessException("Current password is incorrect");

                // Generate new password hash
                passwordService.CreatePasswordHash(newPassword, out byte[] passwordHash, out byte[] passwordSalt);

                student.PasswordHash = passwordHash;
                student.PasswordSalt = passwordSalt;
                student.UpdatedAt = DateTime.UtcNow;

                await context.SaveChangesAsync();
                logger.LogInformation("Password changed for student {StudentId}", studentId);

                return true;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to change password for student {StudentId}", studentId);
                throw;
            }
        }

        // ==================== RESET STUDENT PASSWORD (Admin) ====================

        public async Task<string> ResetPasswordAsync(int studentId, int adminId)
        {
            try
            {
                // Verify admin
                var admin = await context.Admins.FindAsync(adminId) ?? throw new UnauthorizedAccessException("Admin not found");
                var student = await context.Students.FindAsync(studentId) ?? throw new KeyNotFoundException("Student not found");

                // Generate random password
                var newPassword = GenerateRandomPassword();

                // Hash new password
                passwordService.CreatePasswordHash(newPassword, out byte[] passwordHash, out byte[] passwordSalt);

                student.PasswordHash = passwordHash;
                student.PasswordSalt = passwordSalt;
                student.UpdatedAt = DateTime.UtcNow;

                await context.SaveChangesAsync();
                logger.LogInformation("Password reset for student {StudentId} by admin {AdminId}", studentId, adminId);

                return newPassword;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to reset password for student {StudentId}", studentId);
                throw;
            }
        }

        // ==================== GET STUDENT STATISTICS ====================

        public async Task<StudentStatisticsDto> GetStudentStatisticsAsync(int studentId)
        {
            try
            {
                var student = await context.Students
                    .Include(s => s.Enrollments)
                    !.ThenInclude(e => e.Course)
                    .Include(s => s.Attendances)
                    .FirstOrDefaultAsync(s => s.Id == studentId) ?? throw new KeyNotFoundException("Student not found");
                var completedEnrollments = student.Enrollments?.Where(e => e.Status == "Completed").ToList() ?? new List<Enrollment>();
                var currentEnrollments = student.Enrollments?.Where(e => e.Status == "Enrolled").ToList() ?? new List<Enrollment>();

                return new StudentStatisticsDto
                {
                    StudentId = studentId,
                    StudentName = student.FullName,

                    // Enrollment Statistics
                    TotalCoursesTaken = student.Enrollments?.Count ?? 0,
                    CompletedCourses = completedEnrollments.Count,
                    CurrentCourses = currentEnrollments.Count,
                    FailedCourses = completedEnrollments.Count(e => e.Grade < 60),

                    // Academic Statistics
                    GPA = student.CurrentGPA,
                    TotalCreditsEarned = student.TotalCredits,
                    CreditsRequired = student.CreditRequired,
                    ProgressPercentage = student.CreditRequired > 0
                        ? (student.TotalCredits / student.CreditRequired) * 100
                        : 0,

                    // Grade Distribution
                    GradeDistribution = new GradeDistributionDto
                    {
                        A = completedEnrollments.Count(e => e.LetterGrade == "A" || e.LetterGrade == "A-"),
                        B = completedEnrollments.Count(e => e.LetterGrade == "B+" || e.LetterGrade == "B" || e.LetterGrade == "B-"),
                        C = completedEnrollments.Count(e => e.LetterGrade == "C+" || e.LetterGrade == "C" || e.LetterGrade == "C-"),
                        D = completedEnrollments.Count(e => e.LetterGrade == "D"),
                        F = completedEnrollments.Count(e => e.LetterGrade == "F")
                    },

                    // Attendance Statistics
                    AverageAttendance = student.Attendances != null && student.Attendances.Any()
                        ? student.Attendances.Average(a => a.Status == "Present" ? 100 : 0)
                        : 0,

                    // Academic Standing
                    AcademicStanding = CalculateAcademicStanding(student.CurrentGPA),

                    // Semester Breakdown
                    SemesterBreakdown = student.Enrollments?
                        .Where(e => e.Semester != 0)
                        .GroupBy(e => e.Semester)
                        .Select(g => new SemesterBreakdownDto
                        {
                            Semester = g.Key!,
                            CoursesCount = g.Count(),
                            AverageGrade = g.Average(e => e.Grade),
                            CreditsEarned = g.Sum(e => e.Course?.Credits ?? 0)
                        }).ToList() ?? []
                };
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to get statistics for student {StudentId}", studentId);
                throw;
            }
        }

        // ==================== SEARCH STUDENTS ====================

        public async Task<IEnumerable<StudentDto>> SearchStudentsAsync(string searchTerm, int? departmentId = null)
        {
            try
            {
                var query = context.Students
                    .Include(s => s.Department)
                    .Include(s => s.Program)
                    .Where(s => s.IsActive);

                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    query = query.Where(s =>
                        s.FirstName.Contains(searchTerm) ||
                        s.LastName.Contains(searchTerm) ||
                        s.Email.Contains(searchTerm) ||
                        (s.StudentNumber != null && s.StudentNumber.Contains(searchTerm)));
                }

                if (departmentId.HasValue)
                {
                    query = query.Where(s => s.DepartmentId == departmentId);
                }

                var students = await query
                    .OrderBy(s => s.LastName)
                    .ThenBy(s => s.FirstName)
                    .Select(s => MapToStudentDto(s))
                    .ToListAsync();

                return students;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to search students");
                throw;
            }
        }

        // ==================== GET STUDENT BY EMAIL ====================

        public async Task<StudentDto> GetStudentByEmailAsync(GetStudentDto dto)
        {
            try
            {
                if (dto.Email is null)
                {
                    throw new Exception("No Email");
                }
                var student = await context.Students
                    .Include(s => s.Department)
                    .Include(s => s.Program)
                    .FirstOrDefaultAsync(s => s.Email == dto.Email)
                     ?? throw new KeyNotFoundException($"Student with email {dto.Email} not found");
                using var hmac = new HMACSHA512(student.PasswordSalt);
                var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(dto.Password));
                for (int i = 0; i < computedHash.Length; i++)
                {
                    if (computedHash[i] != student.PasswordHash[i])
                        throw new Exception("wrong password");
                }
                return MapToStudentDto(student);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to get student by email {Email}", dto.Email);
                throw;
            }
        }

        // ==================== GET STUDENT BY STUDENT NUMBER ====================

        public async Task<StudentDto> GetStudentByStudentNumberAsync(GetStudentDto dto)
        {
            try
            {
                if (dto.StudentNumber is null)
                {
                    throw new Exception("No StudentNumber");
                }
                var student = await context.Students
                    .Include(s => s.Department)
                    .Include(s => s.Program)
                    .FirstOrDefaultAsync(s => s.StudentNumber == dto.StudentNumber)
                    ?? throw new KeyNotFoundException($"Student with number {dto.StudentNumber} not found");
                using var hmac = new HMACSHA512(student.PasswordSalt);
                var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(dto.Password));
                for (int i = 0; i < computedHash.Length; i++)
                {
                    if (computedHash[i] != student.PasswordHash[i])
                        throw new Exception("wrong password");
                }
                return MapToStudentDto(student);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to get student by number {StudentNumber}", dto.StudentNumber);
                throw;
            }
        }

        // ==================== BULK STUDENT OPERATIONS ====================

        // public async Task<BulkOperationResult> BulkCreateStudentsAsync(List<CreateStudentDto> students)
        // {
        //     var result = new BulkOperationResult
        //     {
        //         Total = students.Count,
        //         Successful = 0,
        //         Failed = 0,
        //         Errors = new List<string>()
        //     };

        //     using var transaction = await context.Database.BeginTransactionAsync();

        //     try
        //     {
        //         foreach (var dto in students)
        //         {
        //             try
        //             {
        //                 await CreateStudentAsync(dto);
        //                 result.Successful++;
        //             }
        //             catch (Exception ex)
        //             {
        //                 result.Failed++;
        //                 result.Errors.Add($"Student {dto.Email}: {ex.Message}");
        //             }
        //         }

        //         await transaction.CommitAsync();
        //         logger.LogInformation("Bulk student creation completed: {Successful}/{Total} successful",
        //             result.Successful, result.Total);

        //         return result;
        //     }
        //     catch (Exception ex)
        //     {
        //         await transaction.RollbackAsync();
        //         logger.LogError(ex, "Bulk student creation failed");
        //         throw;
        //     }
        // }

        // public async Task<BulkOperationResult> BulkUpdateStudentStatusAsync(List<int> studentIds, bool isActive, int adminId)
        // {
        //     var result = new BulkOperationResult
        //     {
        //         Total = studentIds.Count,
        //         Successful = 0,
        //         Failed = 0,
        //         Errors = new List<string>()
        //     };

        //     try
        //     {
        //         // Verify admin
        //         var admin = await context.Admins.FindAsync(adminId);
        //         if (admin == null)
        //             throw new UnauthorizedAccessException("Admin not found");

        //         foreach (var studentId in studentIds)
        //         {
        //             try
        //             {
        //                 var student = await context.Students.FindAsync(studentId);
        //                 if (student != null)
        //                 {
        //                     student.IsActive = isActive;
        //                     student.UpdatedAt = DateTime.UtcNow;
        //                     result.Successful++;
        //                 }
        //                 else
        //                 {
        //                     result.Failed++;
        //                     result.Errors.Add($"Student {studentId} not found");
        //                 }
        //             }
        //             catch (Exception ex)
        //             {
        //                 result.Failed++;
        //                 result.Errors.Add($"Student {studentId}: {ex.Message}");
        //             }
        //         }

        //         await context.SaveChangesAsync();
        //         logger.LogInformation("Bulk student status update completed: {Successful}/{Total}",
        //             result.Successful, result.Total);

        //         return result;
        //     }
        //     catch (Exception ex)
        //     {
        //         logger.LogError(ex, "Bulk student status update failed");
        //         throw;
        //     }
        // }


        // ==================== Get Schedule ======================
        public async Task<IEnumerable<ScheduleDto>?> GetStudentSchedulesAsync(int studentId)
        {
            var schedules = await (
                from enrollment in context.Enrollments
                where enrollment.StudentId == studentId && enrollment.IsActive
                join schedule in context.Schedules on enrollment.CourseId equals schedule.CourseId
                join course in context.Courses on enrollment.CourseId equals course.Id
                select new ScheduleDto
                {
                    CourseId = schedule.CourseId,
                    CourseName = course.Title,
                    CourseCode = course.Code,
                    Building = schedule.Building,
                    DayOfWeek = schedule.DayOfWeek,
                    StartTime = schedule.StartTime,
                    EndTime = schedule.EndTime,
                    RoomNumber = schedule.RoomNumber,
                    ScheduleType = schedule.ScheduleType
                })
                .ToListAsync();

            return schedules;
        }

        // ==================== HELPER METHODS ====================

        private StudentDto MapToStudentDto(Student student)
        {
            return new StudentDto
            {
                Id = student.Id,
                FullName = student.FullName,
                Email = student.Email,
                PhoneNumber = student.PhoneNumber,
                StudentNumber = student.StudentNumber ?? "N/A",
                DepartmentName = student.Department?.Name ?? "Not Assigned",  // Use ?. and null-coalescing
                ProgramName = student.Program?.Name ?? "Not Assigned",        // Use ?. and null-coalescing
                CurrentSemester = student.CurrentSemester,
                CurrentGPA = student.CurrentGPA,
                TotalCredits = student.TotalCredits,
                IsActive = student.IsActive,
                EnrollmentDate = student.EnrollmentDate,
                CreatedAt = student.CreatedAt
            };
        }

        private double GradeToGradePoints(string? letterGrade)
        {
            return letterGrade switch
            {
                "A" => 4.0,
                "A-" => 3.7,
                "B+" => 3.3,
                "B" => 3.0,
                "B-" => 2.7,
                "C+" => 2.3,
                "C" => 2.0,
                "C-" => 1.7,
                "D" => 1.0,
                "F" => 0.0,
                _ => 0.0
            };
        }

        private string CalculateAcademicStanding(double gpa)
        {
            if (gpa >= 3.5) return "Honors";
            if (gpa >= 3.0) return "Good Standing";
            if (gpa >= 2.0) return "Satisfactory";
            if (gpa >= 1.0) return "Academic Probation";
            return "Academic Warning";
        }

        private string GenerateRandomPassword(int length = 12)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        // Add to StudentService class
        public async Task<IEnumerable<UpcomingExamDto>> GetUpcomingExamsAsync(int studentId, int daysAhead = 30)
        {
            try
            {
                // First verify student exists
                var student = await context.Students
                    .FirstOrDefaultAsync(s => s.Id == studentId)
                    ?? throw new KeyNotFoundException($"Student with ID {studentId} not found");

                // Get current date and future date limit
                var currentDate = DateTime.UtcNow.Date;
                var futureDate = currentDate.AddDays(daysAhead);

                // Get all exams for courses the student is enrolled in
                var upcomingExams = await context.Exams
                    .Include(e => e.Course)
                        .ThenInclude(c => c!.Doctor)
                    .Include(e => e.ExamResults)
                    .Where(e => e.ExamDate >= currentDate &&
                               e.ExamDate <= futureDate &&
                               e.Status != "Cancelled" &&
                               e.Course != null &&
                               e.Course.Enrollments != null &&
                               e.Course.Enrollments.Any(en => en.StudentId == studentId && en.Status == "Enrolled"))
                    .OrderBy(e => e.ExamDate)
                    .ThenBy(e => e.StartTime)
                    .Select(e => new UpcomingExamDto
                    {
                        ExamId = e.Id,
                        ExamTitle = e.Title ?? "Untitled Exam",
                        ExamType = e.ExamType ?? "Standard",
                        ExamDate = e.ExamDate,
                        StartTime = e.StartTime,
                        EndTime = e.EndTime,
                        Location = e.Location ?? "TBD",
                        DurationInMinutes = e.DurationInMinutes,
                        TotalMarks = e.TotalMarks,
                        PassingMarks = e.PassingMarks,

                        // Course Information
                        CourseId = e.Course!.Id,
                        CourseName = e.Course.Title,
                        CourseCode = e.Course.Code,
                        CourseTitle = e.Course.Title,

                        // Doctor Information
                        DoctorId = e.DoctorId,
                        DoctorName = e.Course.Doctor != null ? e.Course.Doctor.FullName : "Not Assigned",

                        // Status
                        Status = e.Status ?? "Scheduled",
                        IsPassed = e.ExamResults != null && e.ExamResults.Any(r => r.StudentId == studentId && r.IsPassed),
                        IsCompleted = e.ExamResults != null && e.ExamResults.Any(r => r.StudentId == studentId),

                        // Student's info
                        HasSubmitted = e.ExamResults != null && e.ExamResults.Any(r => r.StudentId == studentId),
                        StudentScore = e.ExamResults != null
                            ? e.ExamResults.Where(r => r.StudentId == studentId).Select(r => (double?)r.MarksObtained).FirstOrDefault()
                            : null
                    })
                    .ToListAsync();

                // Calculate days remaining and time until exam
                foreach (var exam in upcomingExams)
                {
                    var examDateTime = exam.ExamDate.Date + exam.StartTime;
                    var timeUntil = examDateTime - DateTime.UtcNow;

                    exam.DaysRemaining = (int)Math.Ceiling(timeUntil.TotalDays);
                    exam.TimeUntilExam = FormatTimeUntil(timeUntil);
                }

                return upcomingExams;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to get upcoming exams for student {StudentId}", studentId);
                throw;
            }
        }

        // Helper method to format time until exam
        private string FormatTimeUntil(TimeSpan timeUntil)
        {
            if (timeUntil.TotalDays >= 7)
                return $"{(int)timeUntil.TotalDays} days";
            if (timeUntil.TotalDays >= 1)
                return $"{(int)timeUntil.TotalDays} days and {timeUntil.Hours} hours";
            if (timeUntil.TotalHours >= 1)
                return $"{timeUntil.Hours} hours and {timeUntil.Minutes} minutes";
            if (timeUntil.TotalMinutes >= 1)
                return $"{timeUntil.Minutes} minutes";
            return "Less than a minute";
        }
    }
}