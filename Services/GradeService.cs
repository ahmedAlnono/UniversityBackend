using Microsoft.EntityFrameworkCore;
using University.Data;
using University.DTOs;
using University.Interfaces;
using University.Models;

namespace University.Services
{
    public class GradeService(AppDbContext context, ILogger<GradeService> logger) : IGradeService
    {
        private readonly AppDbContext _context = context;
        private readonly ILogger<GradeService> _logger = logger;

        public async Task<StudentGradesResponseDto> GetStudentGradesAsync(int studentId, int? semester = null)
        {
            try
            {
                // Build the query for enrollments with grades
                var query = _context.Enrollments
                    .Include(e => e.Course)
                        .ThenInclude(c => c!.Doctor)
                    .Where(e => e.StudentId == studentId &&
                               e.Status == "Completed" &&
                               e.Grade > 0);

                // Apply semester filter if provided
                if (semester.HasValue)
                {
                    query = query.Where(e => e.Semester == semester.Value);
                }

                // Get raw data from database (no calculated fields)
                var rawEnrollments = await query
                    .OrderByDescending(e => e.Semester)
                    .ThenBy(e => e.Course != null ? e.Course.Code : "")
                    .ToListAsync();  // Get all data first

                // Process in memory
                var enrollments = rawEnrollments.Select(e => new StudentGradeDto
                {
                    Id = e.Id,
                    CourseCode = e.Course?.Code ?? "N/A",
                    CourseName = e.Course?.Title ?? "Unknown Course",
                    Semester = e.Semester,
                    DoctorName = e.Course?.Doctor?.FullName ?? "Not Assigned",
                    Credits = e.Course?.Credits ?? 0,
                    Grade = e.LetterGrade ?? "N/A",
                    Percentage = e.Grade ?? 0,
                    GradePoints = ConvertPercentageToGradePoints(e.Grade ?? 0)
                }).ToList();


                // Get available semesters for this student
                var availableSemesters = await GetAvailableSemestersAsync(studentId);

                // Calculate statistics
                var statistics = await GetStudentStatisticsAsync(studentId, semester);

                return new StudentGradesResponseDto
                {
                    Grades = enrollments,
                    Statistics = statistics,
                    AvailableSemesters = availableSemesters
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get grades for student {StudentId}", studentId);
                throw;
            }
        }

        public async Task<List<int>> GetAvailableSemestersAsync(int studentId)
        {
            try
            {
                var semesters = await _context.Enrollments
                    .Where(e => e.StudentId == studentId &&
                               e.Status == "Completed")
                    .Select(e => e.Semester)
                    .Distinct()
                    .OrderByDescending(s => s)
                    .ToListAsync();

                return semesters;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get available semesters for student {StudentId}", studentId);
                throw;
            }
        }

        public async Task<SemesterStatisticsDto> GetStudentStatisticsAsync(int studentId, int? semester = null)
        {
            try
            {
                // Get all completed enrollments for cumulative GPA
                var allEnrollments = await _context.Enrollments
                    .Include(e => e.Course)
                    .Where(e => e.StudentId == studentId &&
                               e.Status == "Completed" &&
                               e.Grade > 0)
                    .ToListAsync();

                // Get current semester enrollments
                var semesterEnrollments = allEnrollments;
                if (semester.HasValue)  // ✅ HasValue works on nullable int
                {
                    semesterEnrollments = allEnrollments
                        .Where(e => e.Semester == semester.Value)
                        .ToList();
                }

                // Calculate cumulative GPA (all semesters) - using 4.0 scale
                double cumulativeGPA = CalculateGPA(allEnrollments);

                // Calculate semester GPA - using 4.0 scale
                double semesterGPA = CalculateGPA(semesterEnrollments);

                // Calculate GPA change (compare with previous semester)
                double gpaChange = await CalculateGPAChangeAsync(studentId, semester);

                // Calculate total courses and credits
                int totalCourses = semesterEnrollments.Count;
                int totalCredits = semesterEnrollments.Sum(e => e.Course?.Credits ?? 0);

                // Calculate average score (percentage 0-100)
                double averageScore = semesterEnrollments.Any()
                    ? semesterEnrollments.Average(e => e.Grade??0)
                    : 0;

                return new SemesterStatisticsDto
                {
                    CumulativeGPA = Math.Round(cumulativeGPA, 2),
                    SemesterGPA = Math.Round(semesterGPA, 2),
                    GPAChange = Math.Round(gpaChange, 2),
                    TotalCourses = totalCourses,
                    TotalCredits = totalCredits,
                    AverageScore = Math.Round(averageScore, 2)
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get statistics for student {StudentId}", studentId);
                throw;
            }
        }

        // Helper method to calculate GPA from enrollments (using 100-scale percentage)
        private double CalculateGPA(List<Enrollment> enrollments)
        {
            if (!enrollments.Any())
                return 0;

            double totalGradePoints = 0;
            int totalCredits = 0;

            foreach (var enrollment in enrollments)
            {
                // Convert percentage (0-100) to grade points (0-4)
                var gradePoints = ConvertPercentageToGradePoints(enrollment.Grade ?? 0);
                var credits = enrollment.Course?.Credits ?? 0;

                totalGradePoints += gradePoints * credits;
                totalCredits += credits;
            }

            return totalCredits > 0 ? totalGradePoints / totalCredits : 0;
        }

        // Helper method to calculate GPA change
        private async Task<double> CalculateGPAChangeAsync(int studentId, int? currentSemester)
        {
            try
            {
                if (!currentSemester.HasValue)  // ✅ Check if semester has value
                    return 0;

                // Get all semesters
                var semesters = await _context.Enrollments
                    .Where(e => e.StudentId == studentId &&
                               e.Status == "Completed")
                    .Select(e => e.Semester)
                    .Distinct()
                    .OrderByDescending(s => s)
                    .ToListAsync();

                // Find current semester index
                var currentIndex = semesters.FindIndex(s => s == currentSemester.Value);

                // Get previous semester
                if (currentIndex + 1 < semesters.Count)
                {
                    var previousSemester = semesters[currentIndex + 1];

                    var currentGPA = await GetSemesterGPAAsync(studentId, currentSemester.Value);
                    var previousGPA = await GetSemesterGPAAsync(studentId, previousSemester);

                    return currentGPA - previousGPA;
                }

                return 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to calculate GPA change");
                return 0;
            }
        }

        private async Task<double> GetSemesterGPAAsync(int studentId, int semester)
        {
            var enrollments = await _context.Enrollments
                .Include(e => e.Course)
                .Where(e => e.StudentId == studentId &&
                           e.Status == "Completed" &&
                           e.Semester == semester &&
                           e.Grade > 0)
                .ToListAsync();

            return CalculateGPA(enrollments);
        }

        // Convert percentage (0-100) to grade points (0-4)
        private double ConvertPercentageToGradePoints(double percentage)
        {
            if (percentage >= 90) return 4.0;
            if (percentage >= 85) return 3.7;
            if (percentage >= 80) return 3.3;
            if (percentage >= 75) return 3.0;
            if (percentage >= 70) return 2.7;
            if (percentage >= 65) return 2.3;
            if (percentage >= 60) return 2.0;
            if (percentage >= 55) return 1.7;
            if (percentage >= 50) return 1.0;
            return 0.0;
        }
    }
}
