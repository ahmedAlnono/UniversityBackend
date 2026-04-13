using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using University.Data;
using University.DTOs;
using University.Models;
using University.Interfaces;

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
                if (await context.Courses.AnyAsync(c => c.Code == dto.Code || c.Title == dto.Title))
                {
                    throw new Exception("Course code allready exist");
                }

                var department = await context.Departments
                .Include(d => d.Programs)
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
                if (dto.Title is not null)
                    course.Title = dto.Title;
                if (dto.Description is not null)
                    course.Description = dto.Description;
                if (dto.Credits.HasValue)
                    course.Credits = (int)dto.Credits;
                if (dto.HoursPerWeek.HasValue)
                    course.HoursPerWeek = (int)dto.HoursPerWeek;
                if (dto.DoctorId.HasValue)
                    course.DoctorId = dto.DoctorId;
                if (dto.PrerequisiteCourseId.HasValue)
                    course.PrerequisiteCourseId = dto.PrerequisiteCourseId;
                if (dto.MaxStudents.HasValue)
                    course.MaxStudents = (int)dto.MaxStudents;
                if (dto.IsActive.HasValue)
                    course.IsActive = (bool)dto.IsActive;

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
                if (!await context.Doctors.AnyAsync(d => d.Id == doctorId))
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
                    StartDate = dto.StartDate
                };

                context.CourseMaterials.Add(material);
                await context.SaveChangesAsync();
                return material.Id;
            }
            catch (System.Exception ex)
            {
                logger.LogWarning(ex, "fail to create course material with doctorId {id}", doctorId);
                throw;
            }
        }
        public async Task<bool?> DeleteCourseMaterialAsync(int materialId)
        {
            try
            {
                var material = await context.CourseMaterials
                .FirstOrDefaultAsync(m => m.Id == materialId)
                ?? throw new Exception("Material not found");
                context.CourseMaterials.Remove(material);
                await context.SaveChangesAsync();
                return true;
            }
            catch (System.Exception)
            {
                logger.LogWarning("fail to delete material {materialId}", materialId);
                throw;
            }
        }

        public async Task<IEnumerable<CourseDto>?> SearchAvilableCoursesAsync(int StudentId)
        {
            try
            {
                var student = await context
                .Students
                .FirstOrDefaultAsync(s => s.Id == StudentId)
                ?? throw new Exception("student not found");

                var courses = await context
                .Courses
                .Include(c => c.Department)
                .Include(c => c.Program)
                .Include(c => c.Doctor)
                .Where(c => c.ProgramId == student.ProgramId
                && c.Department != null && c.Program != null && c.Doctor != null
                && c.IsActive)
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
                if (!await context.Admins.AnyAsync(a => a.Id == adminId))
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
                if (!await context.Doctors.AnyAsync(d => d.Id == doctorId))
                {
                    throw new Exception("you are not doctor");
                }
                var courses = await context.Courses
                .Where(c => c.DoctorId == doctorId)
                .ToListAsync();
                memoryCache.Set(DOCTOR_COURSES_CACHE_KEY_PREFIX + doctorId, courses);
                return courses;
            }
            catch (System.Exception)
            {

                throw;
            }
        }

        public async Task<IEnumerable<CourseMaterialDto?>> StudentCourseMaterialsAsync(int studentId, int enrollmentId)
        {
            try
            {
                var student = await context.Students
                .FirstOrDefaultAsync(s => s.Id == studentId)
                ?? throw new Exception("student not found");
                if (student.CreditRequired > 10)
                {
                    throw new Exception("you must pay your cridits");
                }
                var enrollment = await context.Enrollments
                .FirstOrDefaultAsync(e => e.Id == enrollmentId)
                ?? throw new Exception("enrollment not found");
                if (!enrollment.IsActive)
                {
                    throw new Exception("enrollment not active");
                }

                return await context.CourseMaterials
                .Where(c => c.CourseId == enrollment.CourseId)
                .OrderBy(c => c.UploadedAt)
                .Select(c => new CourseMaterialDto
                {
                    Id = c.Id,
                    Title = c.Title,
                    Description = c.Description,
                    CourseId = c.CourseId,
                    DoctorId = c.DoctorId,
                    MaterialType = c.MaterialType,
                    FileUrl = c.FileUrl,
                    UploadedAt = c.UploadedAt,
                    Downloads = c.Downloads
                }).ToListAsync();
            }
            catch (System.Exception)
            {

                throw;
            }
        }

        public async Task<IEnumerable<CourseMaterialDto?>> DoctorCourseMaterialsAsync(int doctorId, int courseId)
        {
            try
            {
                var doctor = await context.Doctors
                .FirstOrDefaultAsync(d => d.Id == doctorId)
                ?? throw new Exception("doctor not found");

                if (!await context.Courses
                .AnyAsync(e => e.Id == courseId))
                {
                    return [];
                }

                return await context.CourseMaterials
                .Where(c => c.CourseId == courseId)
                .OrderBy(c => c.UploadedAt)
                .Select(c => new CourseMaterialDto
                {
                    Title = c.Title,
                    Description = c.Description,
                    CourseId = c.CourseId,
                    DoctorId = c.DoctorId,
                    MaterialType = c.MaterialType,
                    FileUrl = c.FileUrl,
                    UploadedAt = c.UploadedAt,
                    Downloads = c.Downloads
                }).ToListAsync();
            }
            catch (System.Exception)
            {

                throw;
            }
        }

        public async Task<IEnumerable<CourseMaterialDto?>> AllDoctorCoursesMaterialsAsync(int doctorId)
        {
            try
            {
                var doctor = await context.Doctors
                .FirstOrDefaultAsync(d => d.Id == doctorId)
                ?? throw new Exception("doctor not found");

                var materials = await context.CourseMaterials
                .Where(m => m.DoctorId == doctor.Id)
                .OrderBy(m => m.StartDate)
                .Select(c => new CourseMaterialDto
                {
                    Id = c.Id,
                    Title = c.Title,
                    Description = c.Description,
                    CourseId = c.CourseId,
                    DoctorId = c.DoctorId,
                    MaterialType = c.MaterialType,
                    FileUrl = c.FileUrl,
                    UploadedAt = c.UploadedAt,
                    Downloads = c.Downloads
                }).ToListAsync();
                return materials;
            }
            catch (System.Exception)
            {

                throw;
            }
        }
        public async Task<IEnumerable<CourseDto>> GetStudentAvilabeCourse(int studentId)
        {
            try
            {
                var student = await context.Students
                .FirstOrDefaultAsync()
                ?? throw new Exception("student not found");
                return await context.Courses
                .Include(c => c.Doctor)
                .Include(c => c.Department)
                .OrderBy(c => c.Semester)
                .Where(c => c.ProgramId == student.ProgramId && c.IsActive)
                .Select(c => new CourseDto
                {
                    Id = c.Id,
                    Title = c.Title,
                    Code = c.Code,
                    Description = c.Description,
                    Credits = c.Credits,
                    HoursPerWeek = c.HoursPerWeek,
                    DoctorName = c.Doctor != null ? c.Doctor.FullName : "Unknown",
                    MaxStudents = c.MaxStudents,
                    EnrolledStudents = c.EnrolledStudents,
                    Semester = c.Semester,
                    AcademicYear = c.AcademicYear,
                    DepartmentName = c.Department!.Name ?? "Unknown",
                    IsActive = c.IsActive

                }).ToListAsync();
            }
            catch (System.Exception)
            {

                throw;
            }
        }

        public async Task<IEnumerable<CourseDto>> GetStudentAvilabeCourseInCurrentSemester(int studentId)
        {
            try
            {
                var student = await context.Students
                .FirstOrDefaultAsync()
                ?? throw new Exception("student not found");
                return await context.Courses
                .Include(c => c.Doctor)
                .OrderBy(c => c.Semester)
                .Where(c => c.ProgramId == student.ProgramId && c.IsActive && c.Semester == student.CurrentSemester)
                .Select(c => new CourseDto
                {
                    Id = c.Id,
                    Title = c.Title,
                    Code = c.Code,
                    Description = c.Description,
                    Credits = c.Credits,
                    HoursPerWeek = c.HoursPerWeek,
                    DoctorName = c.Doctor != null ? c.Doctor.FullName : "Unknown",
                    MaxStudents = c.MaxStudents,
                    EnrolledStudents = c.EnrolledStudents,
                    Semester = c.Semester,
                    AcademicYear = c.AcademicYear,
                    IsActive = c.IsActive
                }).ToListAsync();
            }
            catch (System.Exception)
            {

                throw;
            }
        }

        public async Task<CourseStudentDetailDto> GetCourseDetailsForStudentAsync(int courseId, int studentId)
        {
            try
            {
                // Get course with all necessary includes

                var course = await context.Courses
                    .Include(c => c.Department)
                    .Include(c => c.Program)
                    .Include(c => c.Doctor)
                    .Include(c => c.CourseMaterials)
                    .Include(c => c.Assignments)
                    .Include(c => c.Exams)
                    .Include(c => c.Enrollments)
                    .FirstOrDefaultAsync(c => c.Id == courseId)
                    ?? throw new KeyNotFoundException($"Course with ID {courseId} not found");

                logger.LogInformation("Getting prerequisite for course {CourseId}, PrerequisiteCourseId: {PrereqId}",
                            course.Id, course.PrerequisiteCourseId);

                Enrollment? enrollment = null;
                enrollment = await context.Enrollments
                    .Include(e => e.AssignmentSubmissions)
                    .FirstOrDefaultAsync(e => e.CourseId == courseId && e.StudentId == studentId);


                // Get prerequisites status
                // the error is here
                var prerequisite = await GetPrerequisiteWithStatusAsync(course, studentId);



                // Build the DTO
                var courseDetail = new CourseStudentDetailDto
                {
                    CourseId = course.Id,
                    CourseTitle = course.Title,
                    CourseCode = course.Code,
                    Description = course.Description ?? "No description available",
                    Credits = course.Credits,
                    HoursPerWeek = course.HoursPerWeek,

                    Instructor = new InstructorInfoDto
                    {
                        Id = course.Doctor?.Id ?? 0,
                        FullName = course.Doctor?.FullName ?? "Not Assigned",
                        Email = course.Doctor?.Email ?? "N/A",
                        Office = course.Doctor?.Office ?? "Not specified",
                        OfficeHours = course.Doctor?.OfficeHours ?? "By appointment",
                        Qualification = course.Doctor?.Qualification ?? "N/A"
                    },

                    DepartmentName = course.Department?.Name ?? "Not Assigned",
                    ProgramName = course.Program?.Name ?? "Not Assigned",

                    Schedule = await context.Schedules
                    .Where(s => s.CourseId == courseId)
                    .Select(s => new ScheduleDto
                    {
                        Id = s.Id,
                        DayOfWeek = s.DayOfWeek,
                        StartTime = s.StartTime,
                        EndTime = s.EndTime,
                        RoomNumber = s.RoomNumber,
                        Building = s.Building,
                        ScheduleType = s.ScheduleType,
                        CourseId = s.CourseId,
                        CourseCode = course.Code,  // Now you can set it from the course object
                        CourseName = course.Title
                    })
                    .ToListAsync(),

                    Materials = course.CourseMaterials?.Select(m => new CourseMaterialDto
                    {
                        Id = m.Id,
                        Title = m.Title,
                        Description = m.Description,
                        MaterialType = m.MaterialType,
                        FileUrl = m.FileUrl,
                        UploadedAt = m.UploadedAt
                    }).ToList() ?? new List<CourseMaterialDto>(),

                    Prerequisite = prerequisite,

                    EnrollmentStatus = GetEnrollmentStatus(enrollment, course, prerequisite, studentId),

                    Progress = await GetStudentProgressAsync(course, enrollment, studentId),

                    Assignments = await GetAssignmentsWithStudentStatusAsync(course, enrollment),

                    Exams = await GetExamsWithStudentStatusAsync(course, enrollment),

                    Statistics = await GetCourseStatisticsAsync(course),

                    Resources = await GetCourseResourcesAsync(courseId)
                };

                return courseDetail;
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Failed to get course details for student. CourseId: {CourseId}, StudentId: {StudentId}",
                    courseId, studentId);
                throw;
            }
        }

        // Helper Methods

        private async Task<PrerequisiteDto?> GetPrerequisiteWithStatusAsync(Course course, int? studentId)
        {
            try
            {
                // Check if course has a prerequisite
                if (!course.PrerequisiteCourseId.HasValue || course.PrerequisiteCourseId.Value <= 0)
                {
                    return null;
                }

                // Simple query - get prerequisite course by ID
                var prereqId = course.PrerequisiteCourseId.Value;

                // Use FromSqlRaw to bypass EF Core's query generation issues
                var prerequisite = await context.Courses
                    .FromSqlRaw("SELECT * FROM \"Courses\" WHERE \"Id\" = {0}", prereqId)
                    .FirstOrDefaultAsync();

                if (prerequisite == null)
                {
                    return null;
                }

                bool isCompleted = false;
                double? grade = null;

                // Check if student has completed the prerequisite
                if (studentId.HasValue && studentId.Value > 0)
                {
                    // Simple query for enrollment
                    var completedEnrollment = await context.Enrollments
                        .FromSqlRaw("SELECT * FROM \"Enrollments\" WHERE \"StudentId\" = {0} AND \"CourseId\" = {1} AND \"Status\" = 'Completed'",
                            studentId.Value, prerequisite.Id)
                        .FirstOrDefaultAsync();

                    if (completedEnrollment != null)
                    {
                        isCompleted = true;
                        grade = completedEnrollment.Grade;
                    }
                }

                return new PrerequisiteDto
                {
                    CourseId = prerequisite.Id,
                    CourseCode = prerequisite.Code ?? "N/A",
                    CourseTitle = prerequisite.Title ?? "Unknown Course",
                    IsCompleted = isCompleted,
                    CompletedGrade = grade,
                    Status = isCompleted ? "Completed" : "Not Completed"
                };
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error in GetPrerequisiteWithStatusAsync");
                return null; // Return null instead of throwing to avoid breaking the whole request
            }
        }

        private EnrollmentStatusDto GetEnrollmentStatus(Enrollment? enrollment, Course course,
            PrerequisiteDto? prerequisite, int? studentId)
        {
            var status = new EnrollmentStatusDto();

            if (enrollment != null)
            {
                status.Id = enrollment.Id;
                status.IsEnrolled = true;
                status.IsCompleted = enrollment.Status == "Completed";
                status.IsWaitlisted = enrollment.Status == "Waitlisted";

                if (status.IsCompleted)
                {
                    status.EnrollmentMessage = "You have completed this course";
                    status.CanEnroll = false;
                }
                else if (status.IsEnrolled)
                {
                    status.EnrollmentMessage = "You are currently enrolled in this course";
                    status.CanEnroll = false;
                }
            }
            else
            {
                status.IsEnrolled = false;

                // Check single prerequisite
                if (studentId.HasValue && prerequisite != null && !prerequisite.IsCompleted)
                {
                    status.CanEnroll = false;
                    status.PrerequisiteRequirement = $"{prerequisite.CourseCode}: {prerequisite.CourseTitle}";
                    status.EnrollmentMessage = $"You need to complete {prerequisite.CourseCode} first";
                }
                else if (course.Enrollments?.Count >= course.MaxStudents)
                {
                    status.CanEnroll = false;
                    status.EnrollmentMessage = "Course is full. Join waitlist?";
                    status.IsWaitlisted = true;
                }
                else
                {
                    status.CanEnroll = true;
                    status.EnrollmentMessage = "You are eligible to enroll";
                }
            }

            return status;
        }
        private async Task<StudentCourseProgressDto> GetStudentProgressAsync(Course course,
            Enrollment? enrollment, int? studentId)
        {
            var progress = new StudentCourseProgressDto();

            if (enrollment != null)
            {
                progress.EnrollmentStatus = enrollment.Status;
                progress.EnrollmentDate = enrollment.EnrollmentDate;
                progress.CurrentGrade = enrollment.Grade;
                progress.LetterGrade = enrollment.LetterGrade ?? "N/A";
                progress.AttendancePercentage = enrollment.AttendancePercentage;

                // Assignment Progress
                if (course.Assignments != null && course.Assignments.Any())
                {
                    progress.TotalAssignments = course.Assignments.Count;

                    if (enrollment.AssignmentSubmissions != null)
                    {
                        progress.SubmittedAssignments = enrollment.AssignmentSubmissions.Count;
                        progress.GradedAssignments = enrollment.AssignmentSubmissions
                            .Count(s => s.MarksObtained.HasValue);

                        var gradedSubmissions = enrollment.AssignmentSubmissions
                            .Where(s => s.MarksObtained.HasValue);

                        if (gradedSubmissions.Any())
                        {
                            progress.AssignmentsAverage = gradedSubmissions
                                .Average(s => s.MarksObtained.Value);
                        }
                    }
                }

                // Exam Progress
                if (course.Exams != null && course.Exams.Any())
                {
                    var examResults = await context.ExamResults
                        .Where(r => r.StudentId == studentId &&
                                   course.Exams.Select(e => e.Id).Contains(r.ExamId))
                        .ToListAsync();

                    progress.TotalExams = course.Exams.Count;
                    progress.CompletedExams = examResults.Count;
                    progress.UpcomingExams = course.Exams.Count(e => e.ExamDate > DateTime.UtcNow);

                    if (examResults.Any())
                    {
                        progress.ExamsAverage = examResults.Average(r => r.Percentage);
                    }
                }

                // Calculate overall progress
                var totalPoints = 0.0;
                var earnedPoints = 0.0;

                if (course.Assignments != null)
                {
                    totalPoints += course.Assignments.Sum(a => a.TotalMarks);
                    if (enrollment.AssignmentSubmissions != null)
                    {
                        earnedPoints += enrollment.AssignmentSubmissions
                            .Where(s => s.MarksObtained.HasValue)
                            .Sum(s => s.MarksObtained.Value);
                    }
                }

                if (course.Exams != null && enrollment.StudentId != 0)
                {
                    var examResults = await context.ExamResults
                        .Where(r => r.StudentId == enrollment.StudentId &&
                                   course.Exams.Select(e => e.Id).Contains(r.ExamId))
                        .ToListAsync();

                    totalPoints += course.Exams.Sum(e => e.TotalMarks);
                    earnedPoints += examResults.Sum(r => r.MarksObtained);
                }

                progress.OverallProgress = totalPoints > 0 ? (earnedPoints / totalPoints) * 100 : 0;

                // Predict final grade based on current performance
                progress.PredictedFinalGrade = progress.OverallProgress;

                // Last activity
                var lastSubmission = enrollment.AssignmentSubmissions?
                    .OrderByDescending(s => s.SubmissionDate)
                    .FirstOrDefault();

                progress.LastActivity = lastSubmission?.SubmissionDate;
            }

            return progress;
        }

        private async Task<List<AssignmentSummaryDto>> GetAssignmentsWithStudentStatusAsync(
            Course course, Enrollment? enrollment)
        {
            var assignments = new List<AssignmentSummaryDto>();

            if (course.Assignments == null || !course.Assignments.Any())
                return assignments;

            foreach (var assignment in course.Assignments)
            {
                var submission = enrollment?.AssignmentSubmissions?
                    .FirstOrDefault(s => s.AssignmentId == assignment.Id);

                var isLate = submission != null && submission.SubmissionDate > assignment.DueDate;
                var daysRemaining = (int)Math.Ceiling((assignment.DueDate - DateTime.UtcNow).TotalDays);

                assignments.Add(new AssignmentSummaryDto
                {
                    Id = assignment.Id,
                    Title = assignment.Title,
                    Description = assignment.Description,
                    DueDate = assignment.DueDate,
                    TotalMarks = assignment.TotalMarks,
                    AssignmentType = assignment.AssignmentType,
                    Status = submission?.Status ?? "Not Submitted",
                    ObtainedMarks = submission?.MarksObtained,
                    Feedback = submission?.Feedback,
                    SubmissionDate = submission?.SubmissionDate,
                    IsLate = isLate,
                    DaysRemaining = daysRemaining > 0 ? daysRemaining : 0
                });
            }

            return assignments.OrderBy(a => a.DueDate).ToList();
        }

        private async Task<List<ExamSummaryDto>> GetExamsWithStudentStatusAsync(Course course,
            Enrollment? enrollment)
        {
            var exams = new List<ExamSummaryDto>();

            if (course.Exams == null || !course.Exams.Any())
                return exams;

            foreach (var exam in course.Exams)
            {
                ExamResult? result = null;
                if (enrollment?.StudentId != 0)
                {
                    result = await context.ExamResults
                        .FirstOrDefaultAsync(r => r.ExamId == exam.Id &&
                                                 r.StudentId == enrollment!.StudentId);
                }

                var daysRemaining = (int)Math.Ceiling((exam.ExamDate - DateTime.UtcNow).TotalDays);

                exams.Add(new ExamSummaryDto
                {
                    Id = exam.Id,
                    Title = exam.Title,
                    Description = exam.Description,
                    ExamDate = exam.ExamDate,
                    StartTime = exam.StartTime,
                    EndTime = exam.EndTime,
                    Location = exam.Location,
                    TotalMarks = exam.TotalMarks,
                    PassingMarks = exam.PassingMarks,
                    ExamType = exam.ExamType,
                    Status = exam.Status,
                    ObtainedMarks = result?.MarksObtained,
                    Percentage = result?.Percentage,
                    Grade = result?.Grade,
                    IsCompleted = result != null,
                    DaysRemaining = daysRemaining > 0 ? daysRemaining : 0
                });
            }

            return exams.OrderBy(e => e.ExamDate).ToList();
        }

        private async Task<StudentCourseStatisticsDto> GetCourseStatisticsAsync(Course course)
        {
            var enrollments = course.Enrollments?.Where(e => e.Status == "Completed").ToList() ?? new List<Enrollment>();
            var allEnrollments = course.Enrollments?.ToList() ?? new List<Enrollment>();

            var stats = new StudentCourseStatisticsDto
            {
                TotalEnrolledStudents = allEnrollments.Count,
                AvailableSeats = Math.Max(0, course.MaxStudents - allEnrollments.Count),
                AverageGrade = enrollments.Any() ? enrollments.Average(e => e.Grade) : 0,
                PassRate = enrollments.Any()
                    ? (double)enrollments.Count(e => e.Grade >= 60) / enrollments.Count * 100
                    : 0,
                AverageAttendance = allEnrollments.Any()
                    ? allEnrollments.Average(e => e.AttendancePercentage)
                    : 0,
                TotalMaterials = course.CourseMaterials?.Count ?? 0,
                TotalResources = 0, // Implement if you have resources table
                GradeDistribution = new Dictionary<string, int>
                {
                    ["A"] = enrollments.Count(e => e.Grade >= 90),
                    ["B"] = enrollments.Count(e => e.Grade >= 80 && e.Grade < 90),
                    ["C"] = enrollments.Count(e => e.Grade >= 70 && e.Grade < 80),
                    ["D"] = enrollments.Count(e => e.Grade >= 60 && e.Grade < 70),
                    ["F"] = enrollments.Count(e => e.Grade < 60)
                }
            };

            return stats;
        }

        private async Task<List<ResourceDto>> GetCourseResourcesAsync(int courseId)
        {

            var resources = new List<ResourceDto>();

            return resources;
        }
    }
}